namespace PortalCopa26.Models.Dtos;

/// <summary>Seleção no simulador. <see cref="PosicaoRanking"/> é nula quando a seleção não está no ranking FIFA.</summary>
public sealed record SelecaoSimuladorDto(int Id, string Nome, string CodigoFifa, int? PosicaoRanking);

/// <summary>Grupo da fase de grupos com as suas seleções (cabeça de chave primeiro).</summary>
public sealed record GrupoSimuladorDto(string Codigo, IReadOnlyList<SelecaoSimuladorDto> Selecoes);

/// <summary>Jogo oficial da fase de grupos disponível para simulação.</summary>
public sealed record JogoSimuladorDto(
    int Id,
    int Numero,
    DateTime DataHoraUtc,
    string Grupo,
    SelecaoSimuladorDto Mandante,
    SelecaoSimuladorDto Visitante);

/// <summary>Placar simulado de um jogo. Só conta para a classificação quando <see cref="Completo"/>.</summary>
public readonly record struct PlacarSimuladoDto(int? GolsMandante, int? GolsVisitante)
{
    public static readonly PlacarSimuladoDto Vazio = new(null, null);

    public bool Completo => GolsMandante.HasValue && GolsVisitante.HasValue;
}

/// <summary>Tudo o que o simulador precisa para ser exibido: grupos, jogos e placares da simulação atual.</summary>
public sealed record DadosSimuladorDto(
    IReadOnlyList<GrupoSimuladorDto> Grupos,
    IReadOnlyList<JogoSimuladorDto> Jogos,
    IReadOnlyDictionary<int, PlacarSimuladoDto> Placares);

/// <summary>Linha de uma tabela de classificação.</summary>
public sealed record LinhaClassificacaoDto(
    int Posicao,
    SelecaoSimuladorDto Selecao,
    int Jogos,
    int Vitorias,
    int Empates,
    int Derrotas,
    int GolsPro,
    int GolsContra,
    int Pontos)
{
    public int Saldo => GolsPro - GolsContra;
}

/// <summary>Classificação de um grupo.</summary>
public sealed record ClassificacaoGrupoDto(
    string Grupo,
    IReadOnlyList<LinhaClassificacaoDto> Linhas,
    int JogosCompletos,
    int TotalJogos,
    bool TerceiroEhWildcard)
{
    /// <summary>Verdadeiro enquanto houver jogo do grupo sem placar completo.</summary>
    public bool Provisoria => JogosCompletos < TotalJogos;
}

/// <summary>Terceiro colocado de um grupo na ordem do ranking de terceiros.</summary>
public sealed record TerceiroColocadoDto(int Posicao, string Grupo, LinhaClassificacaoDto Linha, bool Wildcard);

/// <summary>Resultado completo da simulação: classificação de cada grupo e ranking dos terceiros.</summary>
public sealed record ResultadoSimulacaoDto(
    IReadOnlyList<ClassificacaoGrupoDto> Grupos,
    IReadOnlyList<TerceiroColocadoDto> Terceiros,
    int JogosCompletos,
    int TotalJogos)
{
    /// <summary>Verdadeiro enquanto houver jogo da fase de grupos sem placar completo.</summary>
    public bool Provisorio => JogosCompletos < TotalJogos;

    public ClassificacaoGrupoDto? DoGrupo(string codigo) =>
        Grupos.FirstOrDefault(g => string.Equals(g.Grupo, codigo, StringComparison.OrdinalIgnoreCase));
}
