using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>
/// Interruptor de teste: falha toda gravação de resultado, para verificar a mensagem de erro das páginas Fase2,
/// Oitavas, Quartas, Semifinais e Final. Só é registrado com <c>Testes:FalhaGravacaoMataMata=true</c>; sem essa configuração não é usado.
/// </summary>
public sealed class MataMataServiceFalhaSimulada(IMataMataService interno) : IMataMataService
{
    public Task<IReadOnlyList<DiaJogosMataMataDto>> ObterFaseAsync(Fase fase, CancellationToken cancellationToken = default) =>
        interno.ObterFaseAsync(fase, cancellationToken);

    public Task SalvarResultadoAsync(
        int jogoId,
        int? golsMandante,
        int? golsVisitante,
        int? penaltisMandante,
        int? penaltisVisitante,
        CancellationToken cancellationToken = default) =>
        throw new IOException("Falha simulada na gravação (Testes:FalhaGravacaoMataMata).");
}
