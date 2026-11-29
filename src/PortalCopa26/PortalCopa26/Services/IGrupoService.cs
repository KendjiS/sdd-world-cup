using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>Consultas dos grupos da fase de grupos.</summary>
public interface IGrupoService
{
    /// <summary>Grupos em ordem alfabética (A a L), cada um com as suas seleções.</summary>
    Task<IReadOnlyList<GrupoResumoDto>> ObterGruposAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Página Grupos: classificação oficial de cada grupo, ranking de terceiros e jogos com o placar oficial.
    /// Lê somente os resultados oficiais gravados em Jogos; não lê simulações.
    /// </summary>
    Task<GruposPaginaDto> ObterPaginaAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Grava o resultado oficial de um jogo da fase de grupos, ou remove-o com os dois gols nulos.
    /// Lança <see cref="ArgumentException"/> para entrada inválida e <see cref="KeyNotFoundException"/>
    /// quando o jogo não é da fase de grupos.
    /// </summary>
    Task SalvarResultadoAsync(int jogoId, int? golsMandante, int? golsVisitante, CancellationToken cancellationToken = default);
}
