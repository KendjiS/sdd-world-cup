using System.Globalization;

namespace PortalCopa26.Services.Classificacao;

/// <summary>
/// Cálculo puro da classificação da fase de grupos, sem banco, sem DTOs e sem UI.
/// Critérios do grupo (RN-01 de copa2026_regras_negocio.txt): pontos, saldo, gols marcados,
/// pontos e saldo nos confrontos diretos entre as seleções empatadas, fair play e ranking FIFA.
/// Terceiros (Copa2026_Regra_Terceiros_Colocados.txt): pontos, saldo, gols marcados, fair play e ranking FIFA.
/// Fair play não altera a ordem enquanto não houver dados de cartões.
/// </summary>
public static class CalculadoraClassificacao
{
    /// <summary>Quantidade de terceiros colocados que avançam (RN-02).</summary>
    public const int VagasWildcard = 8;

    private const int VitoriaPontos = 3;
    private const int EmpatePontos = 1;

    private static readonly StringComparer Nomes = StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: true);

    /// <summary>
    /// Melhor posição no ranking FIFA primeiro; seleções sem posição ficam atrás das ranqueadas.
    /// Entre seleções sem posição, ordem alfabética do nome (desempate só para determinismo, não oficial).
    /// </summary>
    private static readonly IComparer<SelecaoClassificavel> RankingFifa = Comparer<SelecaoClassificavel>.Create((a, b) =>
    {
        var porRanking = (a.PosicaoRanking ?? int.MaxValue).CompareTo(b.PosicaoRanking ?? int.MaxValue);
        return porRanking != 0 ? porRanking : Nomes.Compare(a.Nome, b.Nome);
    });

    /// <summary>Classifica um grupo a partir das suas seleções e das partidas já completas.</summary>
    public static IReadOnlyList<LinhaClassificacao> ClassificarGrupo(
        IReadOnlyList<SelecaoClassificavel> selecoes,
        IReadOnlyList<PartidaClassificavel> partidas)
    {
        var geral = Somar(selecoes, partidas);

        var ordenadas = new List<SelecaoClassificavel>(selecoes.Count);

        // Critérios 1 a 3; cada bloco ainda empatado vai aos confrontos diretos.
        var blocos = selecoes
            .GroupBy(s => (geral[s.Id].Pontos, geral[s.Id].Saldo, geral[s.Id].GolsPro))
            .OrderByDescending(b => b.Key.Pontos)
            .ThenByDescending(b => b.Key.Saldo)
            .ThenByDescending(b => b.Key.GolsPro);

        foreach (var bloco in blocos)
        {
            var empatadas = bloco.ToList();
            if (empatadas.Count == 1)
            {
                ordenadas.Add(empatadas[0]);
                continue;
            }

            // Critérios 4 e 5: mini-tabela só com as partidas entre as seleções empatadas.
            var ids = empatadas.Select(s => s.Id).ToHashSet();
            var diretas = partidas
                .Where(p => ids.Contains(p.SelecaoMandanteId) && ids.Contains(p.SelecaoVisitanteId))
                .ToList();
            var mini = Somar(empatadas, diretas);

            // Critério de fair play não altera a ordem; critério final: ranking FIFA.
            ordenadas.AddRange(empatadas
                .OrderByDescending(s => mini[s.Id].Pontos)
                .ThenByDescending(s => mini[s.Id].Saldo)
                .ThenBy(s => s, RankingFifa));
        }

        return ordenadas
            .Select((s, i) =>
            {
                var e = geral[s.Id];
                return new LinhaClassificacao(i + 1, s, e.Jogos, e.Vitorias, e.Empates, e.Derrotas, e.GolsPro, e.GolsContra, e.Pontos);
            })
            .ToList();
    }

    /// <summary>Ordena os terceiros colocados e marca os <see cref="VagasWildcard"/> primeiros como wildcards.</summary>
    public static IReadOnlyList<TerceiroColocado> ClassificarTerceiros(IEnumerable<(string Grupo, LinhaClassificacao Linha)> terceiros) =>
        terceiros
            .OrderByDescending(t => t.Linha.Pontos)
            .ThenByDescending(t => t.Linha.Saldo)
            .ThenByDescending(t => t.Linha.GolsPro)
            .ThenBy(t => t.Linha.Selecao, RankingFifa)
            .Select((t, i) => new TerceiroColocado(i + 1, t.Grupo, t.Linha, i < VagasWildcard))
            .ToList();

    private static Dictionary<int, Estatistica> Somar(
        IEnumerable<SelecaoClassificavel> selecoes,
        IEnumerable<PartidaClassificavel> partidas)
    {
        var tabela = selecoes.ToDictionary(s => s.Id, _ => new Estatistica());

        foreach (var partida in partidas)
        {
            if (!tabela.TryGetValue(partida.SelecaoMandanteId, out var mandante)
                || !tabela.TryGetValue(partida.SelecaoVisitanteId, out var visitante))
            {
                continue;
            }

            mandante.Registrar(partida.GolsMandante, partida.GolsVisitante);
            visitante.Registrar(partida.GolsVisitante, partida.GolsMandante);
        }

        return tabela;
    }

    private sealed class Estatistica
    {
        public int Jogos { get; private set; }
        public int Vitorias { get; private set; }
        public int Empates { get; private set; }
        public int Derrotas { get; private set; }
        public int GolsPro { get; private set; }
        public int GolsContra { get; private set; }
        public int Pontos => Vitorias * VitoriaPontos + Empates * EmpatePontos;
        public int Saldo => GolsPro - GolsContra;

        public void Registrar(int golsPro, int golsContra)
        {
            Jogos++;
            GolsPro += golsPro;
            GolsContra += golsContra;

            if (golsPro > golsContra) Vitorias++;
            else if (golsPro == golsContra) Empates++;
            else Derrotas++;
        }
    }
}
