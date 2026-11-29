namespace PortalCopa26.Models.Dtos;

/// <summary>Seleção na grade da página Seleções. <see cref="RankingFifa"/> é nulo para quem não está no ranking.</summary>
public sealed record SelecaoResumoDto(string CodigoFifa, string Nome, string Grupo, string Tecnico, int? RankingFifa);

/// <summary>
/// Jogador do elenco exibido no modal. <see cref="Posicao"/> é o texto de exibição
/// ("Meio-campista"); idade e gols são nulos quando as fontes não informam.
/// </summary>
public sealed record JogadorDto(string Nome, string Posicao, int? Idade, int? Gols, int ParticipacoesCopas, bool Gerado);
