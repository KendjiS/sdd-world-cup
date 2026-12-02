using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>Página Final: 3º lugar, Final e campeão, calculados a partir dos resultados oficiais do mata-mata.</summary>
public interface IFinalCopaService
{
    /// <summary>Os dois jogos com o confronto atual e o campeão (nulo enquanto a Final não tiver vencedor).</summary>
    Task<FinalCopaDto> ObterAsync(CancellationToken cancellationToken = default);
}
