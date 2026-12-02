using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>Jogos e resultados oficiais do mata-mata, com o chaveamento resolvido pelos jogos de origem.</summary>
public interface IMataMataService
{
    /// <summary>Jogos da <paramref name="fase"/>, com os confrontos atuais, agrupados por dia em Brasília.</summary>
    Task<IReadOnlyList<DiaJogosMataMataDto>> ObterFaseAsync(Fase fase, CancellationToken cancellationToken = default);

    /// <summary>
    /// Grava o resultado oficial (gols com prorrogação e, no empate, pênaltis) ou o remove com tudo nulo.
    /// Se o vencedor mudar ou deixar de existir, remove os resultados dos jogos que dependem dele.
    /// Lança <see cref="ArgumentException"/> para entrada inválida, <see cref="KeyNotFoundException"/> para jogo
    /// inexistente ou fora das fases liberadas e <see cref="InvalidOperationException"/> para confronto indefinido.
    /// </summary>
    Task SalvarResultadoAsync(
        int jogoId,
        int? golsMandante,
        int? golsVisitante,
        int? penaltisMandante,
        int? penaltisVisitante,
        CancellationToken cancellationToken = default);
}
