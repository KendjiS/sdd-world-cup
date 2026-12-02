using Microsoft.EntityFrameworkCore;
using PortalCopa26.Models;

namespace PortalCopa26.Tests;

/// <summary>Restrições do banco sobre o vínculo de origem dos jogos do mata-mata.</summary>
public class ChaveamentoModeloTests
{
    [Fact]
    public async Task ExcluirJogoReferenciadoComoOrigemERejeitado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var origem = await db.Jogos.SingleAsync(j => j.Rotulo == "Segundafase 1");
        var oitavas1 = await db.Jogos.SingleAsync(j => j.Rotulo == "Oitavas 1");
        Assert.Equal(origem.Id, oitavas1.JogoOrigemMandanteId);

        db.Jogos.Remove(origem);
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task VinculoSemTipoERejeitado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var linhas = await ExecutarAsync(banco,
            "UPDATE Jogos SET TipoVagaMandante = NULL WHERE Rotulo = 'Oitavas 1'");

        Assert.Null(linhas);
    }

    [Fact]
    public async Task TipoSemVinculoERejeitado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var linhas = await ExecutarAsync(banco,
            "UPDATE Jogos SET TipoVagaMandante = 'Vencedor' WHERE Rotulo = 'Segundafase 1'");

        Assert.Null(linhas);
    }

    [Fact]
    public async Task VagaComOrigemESelecaoERejeitada()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();
        var brasil = await db.Selecoes.SingleAsync(s => s.CodigoFifa == "BRA");

        var oitavas = await db.Jogos.SingleAsync(j => j.Rotulo == "Oitavas 5");
        oitavas.SelecaoMandanteId = brasil.Id;

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    /// <summary>Executa o SQL e devolve as linhas afetadas, ou nulo se o banco rejeitou o comando.</summary>
    private static async Task<int?> ExecutarAsync(BancoDeTeste banco, string sql)
    {
        await using var db = banco.CriarContexto();
        try
        {
            return await db.Database.ExecuteSqlRawAsync(sql);
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return null;
        }
    }
}
