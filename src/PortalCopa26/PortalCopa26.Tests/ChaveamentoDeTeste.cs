using Microsoft.EntityFrameworkCore;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>
/// Monta, pelo próprio registro de resultados, um chaveamento possível pelas fontes até as Semifinais:
/// "Semifinal 1" Alemanha x Espanha e "Semifinal 2" Brasil x Argentina.
/// </summary>
internal static class ChaveamentoDeTeste
{
    /// <summary>
    /// Mandantes vencem 1x0 da Segunda Fase às Quartas, exceto "Oitavas 3" (Portugal 0x1 Espanha). Resultado:
    /// Quartas 1 = GER x RSA, Quartas 2 = ESP x USA, Quartas 3 = BRA x MEX, Quartas 4 = ARG x SUI, todas vencidas pelo mandante.
    /// </summary>
    public static async Task PrepararSemifinaisAsync(BancoDeTeste banco, IMataMataService servico)
    {
        foreach (var n in Enumerable.Range(1, 16))
        {
            await servico.SalvarResultadoAsync(await IdAsync(banco, $"Segundafase {n}"), 1, 0, null, null);
        }

        foreach (var n in Enumerable.Range(1, 8))
        {
            var (gm, gv) = n == 3 ? (0, 1) : (1, 0);
            await servico.SalvarResultadoAsync(await IdAsync(banco, $"Oitavas {n}"), gm, gv, null, null);
        }

        foreach (var n in Enumerable.Range(1, 4))
        {
            await servico.SalvarResultadoAsync(await IdAsync(banco, $"Quartas {n}"), 1, 0, null, null);
        }
    }

    public static async Task<int> IdAsync(BancoDeTeste banco, string rotulo)
    {
        await using var db = banco.CriarContexto();
        return await db.Jogos.Where(j => j.Rotulo == rotulo).Select(j => j.Id).SingleAsync();
    }

    public static async Task<JogoMataMataDto> JogoAsync(IMataMataService servico, Fase fase) =>
        (await servico.ObterFaseAsync(fase)).SelectMany(d => d.Jogos).Single();

    public static async Task<JogoMataMataDto> JogoAsync(IMataMataService servico, Fase fase, string rotulo) =>
        (await servico.ObterFaseAsync(fase)).SelectMany(d => d.Jogos).Single(j => j.Resumo.Rotulo == rotulo);
}
