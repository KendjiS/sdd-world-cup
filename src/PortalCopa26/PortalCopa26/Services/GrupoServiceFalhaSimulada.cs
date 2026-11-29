using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>
/// Interruptor de teste: falha toda gravação de resultado, para verificar a mensagem de erro da página Grupos.
/// Só é registrado com <c>Testes:FalhaGravacaoGrupos=true</c>; sem essa configuração a aplicação não usa esta classe.
/// </summary>
public sealed class GrupoServiceFalhaSimulada(IGrupoService interno) : IGrupoService
{
    public Task<IReadOnlyList<GrupoResumoDto>> ObterGruposAsync(CancellationToken cancellationToken = default) =>
        interno.ObterGruposAsync(cancellationToken);

    public Task<GruposPaginaDto> ObterPaginaAsync(CancellationToken cancellationToken = default) =>
        interno.ObterPaginaAsync(cancellationToken);

    public Task SalvarResultadoAsync(int jogoId, int? golsMandante, int? golsVisitante, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("Falha simulada na gravação (Testes:FalhaGravacaoGrupos).");
}
