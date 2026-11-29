using System.Globalization;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>
/// Cálculo puro da classificação da fase de grupos, sem banco nem UI.
/// Critérios do grupo (RN-01 de copa2026_regras_negocio.txt): pontos, saldo, gols marcados,
/// pontos e saldo nos confrontos diretos entre as seleções empatadas, fair play e ranking FIFA.
/// Terceiros (Copa2026_Regra_Terceiros_Colocados.txt): pontos, saldo, gols marcados, fair play e ranking FIFA.
/// Fair play não altera a ordem: o simulador não registra cartões.
/// </summary>
public static class ClassificacaoCalculadora
{
    /// <summary>Quantidade de terceiros colocados que avançam (RN-02).</summary>
    public const int VagasWildcard = 8;

    private const int VitoriaPontos = 3;
    private const int EmpatePontos = 1;

    private static readonly StringComparer Nomes = StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: true);

    /// <summary>Classifica todos os grupos e os terceiros colocados.</summary>
    public static ResultadoSimulacaoDto Calcular(
        IReadOnlyList<GrupoSimuladorDto> grupos,
        IReadOnlyList<JogoSimuladorDto> jogos,
        IReadOnlyDictionary<int, PlacarSimuladoDto> placares)
    {
        var jogosPorGrupo = jogos.ToLookup(j => j.Grupo);

        var classificacoes = grupos
            .Select(g =>
            {
                var jogosGrupo = jogosPorGrupo[g.Codigo].ToList();
                return (Grupo: g.Codigo,
                        Linhas: ClassificarGrupo(g, jogosGrupo, placares),
                        Completos: jogosGrupo.Count(j => Placar(placares, j.Id).Completo),
                        Total: jogosGrupo.Count);
            })
            .ToList();

        var terceiros = ClassificarTerceiros(classificacoes
            .Where(c => c.Linhas.Count >= 3)
            .Select(c => (c.Grupo, c.Linhas[2])));

        var gruposWildcard = terceiros.Where(t => t.Wildcard).Select(t => t.Grupo).ToHashSet();

        var resultadoGrupos = classificacoes
            .Select(c => new ClassificacaoGrupoDto(c.Grupo, c.Linhas, c.Completos, c.Total, gruposWildcard.Contains(c.Grupo)))
            .ToList();

        return new ResultadoSimulacaoDto(
            resultadoGrupos,
            terceiros,
            classificacoes.Sum(c => c.Completos),
            classificacoes.Sum(c => c.Total));
    }

    /// <summary>Classificação de um grupo, considerando só os jogos com placar completo.</summary>
    public static IReadOnlyList<LinhaClassificacaoDto> ClassificarGrupo(
        GrupoSimuladorDto grupo,
        IReadOnlyList<JogoSimuladorDto> jogos,
        IReadOnlyDictionary<int, PlacarSimuladoDto> placares)
    {
        var completos = jogos
            .Select(j => (Jogo: j, Placar: Placar(placares, j.Id)))
            .Where(x => x.Placar.Completo)
            .ToList();

        var geral = Somar(grupo.Selecoes, completos);

        var ordenadas = new List<SelecaoSimuladorDto>(grupo.Selecoes.Count);

        // Critérios 1 a 3; cada bloco ainda empatado vai aos confrontos diretos.
        var blocos = grupo.Selecoes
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

            // Critérios 4 e 5: mini-tabela só com os jogos entre as seleções empatadas.
            var ids = empatadas.Select(s => s.Id).ToHashSet();
            var diretos = completos
                .Where(x => ids.Contains(x.Jogo.Mandante.Id) && ids.Contains(x.Jogo.Visitante.Id))
                .ToList();
            var mini = Somar(empatadas, diretos);

            // Critério 6 (fair play) não altera a ordem; critério 7: ranking FIFA.
            ordenadas.AddRange(empatadas
                .OrderByDescending(s => mini[s.Id].Pontos)
                .ThenByDescending(s => mini[s.Id].Saldo)
                .ThenBy(s => s, RankingFifa));
        }

        return ordenadas
            .Select((s, i) =>
            {
                var e = geral[s.Id];
                return new LinhaClassificacaoDto(i + 1, s, e.Jogos, e.Vitorias, e.Empates, e.Derrotas, e.GolsPro, e.GolsContra, e.Pontos);
            })
            .ToList();
    }

    /// <summary>Ordena os terceiros colocados e marca os <see cref="VagasWildcard"/> primeiros como wildcards.</summary>
    public static IReadOnlyList<TerceiroColocadoDto> ClassificarTerceiros(IEnumerable<(string Grupo, LinhaClassificacaoDto Linha)> terceiros) =>
        terceiros
            .OrderByDescending(t => t.Linha.Pontos)
            .ThenByDescending(t => t.Linha.Saldo)
            .ThenByDescending(t => t.Linha.GolsPro)
            .ThenBy(t => t.Linha.Selecao, RankingFifa)
            .Select((t, i) => new TerceiroColocadoDto(i + 1, t.Grupo, t.Linha, i < VagasWildcard))
            .ToList();

    /// <summary>
    /// Melhor posição no ranking FIFA primeiro; seleções sem posição ficam atrás das ranqueadas.
    /// Entre seleções sem posição, ordem alfabética do nome (desempate só para determinismo, não oficial).
    /// </summary>
    private static readonly IComparer<SelecaoSimuladorDto> RankingFifa = Comparer<SelecaoSimuladorDto>.Create((a, b) =>
    {
        var porRanking = (a.PosicaoRanking ?? int.MaxValue).CompareTo(b.PosicaoRanking ?? int.MaxValue);
        return porRanking != 0 ? porRanking : Nomes.Compare(a.Nome, b.Nome);
    });

    private static PlacarSimuladoDto Placar(IReadOnlyDictionary<int, PlacarSimuladoDto> placares, int jogoId) =>
        placares.TryGetValue(jogoId, out var placar) ? placar : PlacarSimuladoDto.Vazio;

    private static Dictionary<int, Estatistica> Somar(
        IEnumerable<SelecaoSimuladorDto> selecoes,
        IEnumerable<(JogoSimuladorDto Jogo, PlacarSimuladoDto Placar)> jogos)
    {
        var tabela = selecoes.ToDictionary(s => s.Id, _ => new Estatistica());

        foreach (var (jogo, placar) in jogos)
        {
            if (!tabela.TryGetValue(jogo.Mandante.Id, out var mandante)
                || !tabela.TryGetValue(jogo.Visitante.Id, out var visitante))
            {
                continue;
            }

            mandante.Registrar(placar.GolsMandante!.Value, placar.GolsVisitante!.Value);
            visitante.Registrar(placar.GolsVisitante!.Value, placar.GolsMandante!.Value);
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
