using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>Consultas do ranking FIFA.</summary>
public interface IRankingFifaService
{
    /// <summary>As <paramref name="quantidade"/> primeiras posições do ranking, em ordem de posição.</summary>
    Task<IReadOnlyList<RankingItemDto>> ObterTopAsync(int quantidade, CancellationToken cancellationToken = default);

    /// <summary>
    /// As 48 seleções participantes: primeiro as presentes no ranking, pela posição oficial;
    /// depois as ausentes, em ordem alfabética (pt-BR), sem posição nem pontos.
    /// </summary>
    Task<IReadOnlyList<RankingParticipanteDto>> ObterParticipantesAsync(CancellationToken cancellationToken = default);
}
