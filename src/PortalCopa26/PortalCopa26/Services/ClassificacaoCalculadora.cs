using PortalCopa26.Models.Dtos;
using PortalCopa26.Services.Classificacao;

namespace PortalCopa26.Services;

/// <summary>
/// Adaptador do simulador para o núcleo de classificação (<see cref="CalculadoraClassificacao"/>).
/// Converte os DTOs do simulador para os tipos neutros, aplica a regra de placar completo e
/// converte o resultado de volta. Não contém regra de desempate própria.
/// </summary>
public static class ClassificacaoCalculadora
{
    /// <summary>Quantidade de terceiros colocados que avançam (RN-02).</summary>
    public const int VagasWildcard = CalculadoraClassificacao.VagasWildcard;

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
        var partidas = jogos
            .Select(j => (Jogo: j, Placar: Placar(placares, j.Id)))
            .Where(x => x.Placar.Completo)
            .Select(x => new PartidaClassificavel(x.Jogo.Mandante.Id, x.Jogo.Visitante.Id, x.Placar.GolsMandante!.Value, x.Placar.GolsVisitante!.Value))
            .ToList();

        var selecoes = grupo.Selecoes.Select(ParaClassificavel).ToList();

        return CalculadoraClassificacao.ClassificarGrupo(selecoes, partidas)
            .Select(ParaDto)
            .ToList();
    }

    /// <summary>Ordena os terceiros colocados e marca os <see cref="VagasWildcard"/> primeiros como wildcards.</summary>
    public static IReadOnlyList<TerceiroColocadoDto> ClassificarTerceiros(IEnumerable<(string Grupo, LinhaClassificacaoDto Linha)> terceiros) =>
        CalculadoraClassificacao
            .ClassificarTerceiros(terceiros.Select(t => (t.Grupo, ParaClassificavel(t.Linha))))
            .Select(t => new TerceiroColocadoDto(t.Posicao, t.Grupo, ParaDto(t.Linha), t.Wildcard))
            .ToList();

    private static PlacarSimuladoDto Placar(IReadOnlyDictionary<int, PlacarSimuladoDto> placares, int jogoId) =>
        placares.TryGetValue(jogoId, out var placar) ? placar : PlacarSimuladoDto.Vazio;

    private static SelecaoClassificavel ParaClassificavel(SelecaoSimuladorDto s) =>
        new(s.Id, s.Nome, s.CodigoFifa, s.PosicaoRanking);

    private static SelecaoSimuladorDto ParaSimulador(SelecaoClassificavel s) =>
        new(s.Id, s.Nome, s.CodigoFifa, s.PosicaoRanking);

    private static LinhaClassificacaoDto ParaDto(LinhaClassificacao l) =>
        new(l.Posicao, ParaSimulador(l.Selecao), l.Jogos, l.Vitorias, l.Empates, l.Derrotas, l.GolsPro, l.GolsContra, l.Pontos);

    private static LinhaClassificacao ParaClassificavel(LinhaClassificacaoDto l) =>
        new(l.Posicao, ParaClassificavel(l.Selecao), l.Jogos, l.Vitorias, l.Empates, l.Derrotas, l.GolsPro, l.GolsContra, l.Pontos);
}
