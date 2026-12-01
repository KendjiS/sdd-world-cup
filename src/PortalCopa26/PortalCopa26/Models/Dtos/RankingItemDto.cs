namespace PortalCopa26.Models.Dtos;

/// <summary>Entrada do ranking FIFA. <see cref="CodigoFifa"/> é nulo para seleções fora da Copa.</summary>
public sealed record RankingItemDto(int Posicao, string Selecao, string? CodigoFifa, decimal Pontos);

/// <summary>
/// Seleção participante da Copa com sua posição oficial no ranking FIFA. <see cref="Posicao"/> e
/// <see cref="Pontos"/> são nulos quando a seleção não aparece nas fontes do ranking.
/// </summary>
public sealed record RankingParticipanteDto(int? Posicao, string Nome, string CodigoFifa, decimal? Pontos, string Grupo);
