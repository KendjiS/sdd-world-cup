namespace PortalCopa26.Models.Dtos;

/// <summary>Seleção de um grupo.</summary>
public sealed record SelecaoGrupoDto(string Nome, string CodigoFifa, bool CabecaDeChave);

/// <summary>Grupo da fase de grupos com as suas seleções (cabeça de chave primeiro).</summary>
public sealed record GrupoResumoDto(string Codigo, IReadOnlyList<SelecaoGrupoDto> Selecoes);

/// <summary>
/// Jogo da fase de grupos na página Grupos. O placar é o oficial gravado em Jogos (nulo quando não há
/// resultado completo); <see cref="DataHoraBrasilia"/> já está no horário de Brasília.
/// </summary>
public sealed record JogoGrupoDto(
    int Id,
    int Numero,
    DateTime DataHoraBrasilia,
    SelecaoSimuladorDto Mandante,
    SelecaoSimuladorDto Visitante,
    int? GolsMandante,
    int? GolsVisitante,
    string Estadio,
    string Cidade);

/// <summary>Grupo da página Grupos: classificação oficial e jogos.</summary>
public sealed record GrupoPaginaDto(
    string Codigo,
    ClassificacaoGrupoDto Classificacao,
    IReadOnlyList<JogoGrupoDto> Jogos);

/// <summary>Todos os grupos da página Grupos, em ordem alfabética.</summary>
public sealed record GruposPaginaDto(IReadOnlyList<GrupoPaginaDto> Grupos);
