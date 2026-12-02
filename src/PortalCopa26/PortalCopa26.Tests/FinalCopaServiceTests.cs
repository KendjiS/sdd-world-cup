using PortalCopa26.Models;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>
/// Página Final (FinalCopaService): 3º lugar, Final e campeão. Chaveamento possível pelas fontes:
/// Semifinal 1 Alemanha x Espanha e Semifinal 2 Brasil x Argentina.
/// </summary>
public class FinalCopaServiceTests
{
    [Fact]
    public async Task SemResultados_VagasDescritasESemCampeao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var pagina = await banco.CriarFinalCopa().ObterAsync();

        Assert.Equal(("Perd. Semifinal 1", "Perd. Semifinal 2"), (pagina.TerceiroLugar.Resumo.Mandante.Nome, pagina.TerceiroLugar.Resumo.Visitante.Nome));
        Assert.Equal(("Venc. Semifinal 1", "Venc. Semifinal 2"), (pagina.Final.Resumo.Mandante.Nome, pagina.Final.Resumo.Visitante.Nome));
        Assert.False(pagina.Final.Editavel);
        Assert.Null(pagina.Campeao);
        Assert.Equal(("Hard Rock Stadium", "Miami"), (pagina.TerceiroLugar.Resumo.Estadio.Nome, pagina.TerceiroLugar.Resumo.Estadio.Cidade));
        Assert.Equal(new DateTime(2026, 7, 18, 18, 0, 0), pagina.TerceiroLugar.Resumo.DataHoraBrasilia);
        Assert.Equal(("MetLife Stadium", "Nova York/New Jersey"), (pagina.Final.Resumo.Estadio.Nome, pagina.Final.Resumo.Estadio.Cidade));
        Assert.Equal(new DateTime(2026, 7, 19, 16, 0, 0), pagina.Final.Resumo.DataHoraBrasilia);
    }

    [Fact]
    public async Task UmaSemifinalDecidida_SoUmaVagaDeCadaJogoDefinida()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await ChaveamentoDeTeste.PrepararSemifinaisAsync(banco, servico);
        await servico.SalvarResultadoAsync(await ChaveamentoDeTeste.IdAsync(banco, "Semifinal 1"), 2, 1, null, null);

        var pagina = await banco.CriarFinalCopa().ObterAsync();

        Assert.Equal(("Alemanha", "Venc. Semifinal 2"), (pagina.Final.Resumo.Mandante.Nome, pagina.Final.Resumo.Visitante.Nome));
        Assert.Equal(("Espanha", "Perd. Semifinal 2"), (pagina.TerceiroLugar.Resumo.Mandante.Nome, pagina.TerceiroLugar.Resumo.Visitante.Nome));
        Assert.False(pagina.Final.Resumo.Visitante.Definido);
    }

    [Fact]
    public async Task FinalVencidaPeloBrasil_CampeaoComSeisTitulos()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var finalId = await PrepararFinalAsync(banco);

        await banco.CriarMataMata().SalvarResultadoAsync(finalId, 1, 2, null, null);

        var campeao = (await banco.CriarFinalCopa().ObterAsync()).Campeao;
        Assert.Equal(("Brasil", "BRA", 6), (campeao!.Nome, campeao.CodigoFifa, campeao.TitulosMundiais));
    }

    [Fact]
    public async Task ResultadoDaFinalAlterado_CampeaoRecalculado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var finalId = await PrepararFinalAsync(banco);
        var servico = banco.CriarMataMata();
        await servico.SalvarResultadoAsync(finalId, 1, 2, null, null);

        await servico.SalvarResultadoAsync(finalId, 1, 0, null, null);

        var campeao = (await banco.CriarFinalCopa().ObterAsync()).Campeao;
        Assert.Equal(("GER", 5), (campeao!.CodigoFifa, campeao.TitulosMundiais));
    }

    [Fact]
    public async Task FinalNosPenaltis_CampeaoPeloPlacarDosPenaltis()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var finalId = await PrepararFinalAsync(banco);

        await banco.CriarMataMata().SalvarResultadoAsync(finalId, 2, 2, 5, 3);

        var pagina = await banco.CriarFinalCopa().ObterAsync();
        Assert.True(pagina.Final.DecididoNosPenaltis);
        Assert.Equal("GER", pagina.Campeao!.CodigoFifa);
    }

    [Fact]
    public async Task ResultadoDaFinalRemovido_SemCampeao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var finalId = await PrepararFinalAsync(banco);
        var servico = banco.CriarMataMata();
        await servico.SalvarResultadoAsync(finalId, 1, 2, null, null);

        await servico.SalvarResultadoAsync(finalId, null, null, null, null);

        var pagina = await banco.CriarFinalCopa().ObterAsync();
        Assert.Null(pagina.Campeao);
        Assert.False(pagina.Final.TemResultado);
    }

    [Fact]
    public async Task CampeaoSemTitulosAnteriores_UmTitulo()
    {
        var pasta = Directory.CreateTempSubdirectory("portalcopa-titulos").FullName;
        try
        {
            await File.WriteAllTextAsync(Path.Combine(pasta, TitulosMundiais.NomeArquivo), "[]");
            await using var banco = await BancoDeTeste.CriarAsync();
            var finalId = await PrepararFinalAsync(banco);
            await banco.CriarMataMata().SalvarResultadoAsync(finalId, 1, 2, null, null);

            var campeao = (await banco.CriarFinalCopa(new TitulosMundiais(pasta)).ObterAsync()).Campeao;

            Assert.Equal(("BRA", 1), (campeao!.CodigoFifa, campeao.TitulosMundiais));
        }
        finally
        {
            Directory.Delete(pasta, recursive: true);
        }
    }

    [Fact]
    public async Task SemifinalAlteradaDepoisDaFinal_ResultadoDaFinalRemovidoESemCampeao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var finalId = await PrepararFinalAsync(banco);
        var servico = banco.CriarMataMata();
        await servico.SalvarResultadoAsync(finalId, 1, 2, null, null);

        await servico.SalvarResultadoAsync(await ChaveamentoDeTeste.IdAsync(banco, "Semifinal 1"), 1, 2, null, null);

        var pagina = await banco.CriarFinalCopa().ObterAsync();
        Assert.Equal("ESP", pagina.Final.Resumo.Mandante.CodigoFifa);
        Assert.False(pagina.Final.TemResultado);
        Assert.Null(pagina.Campeao);
    }

    /// <summary>Semifinal 1 Alemanha 2x1 Espanha e Semifinal 2 Brasil 1x0 Argentina: Final = Alemanha x Brasil.</summary>
    private static async Task<int> PrepararFinalAsync(BancoDeTeste banco)
    {
        var servico = banco.CriarMataMata();
        await ChaveamentoDeTeste.PrepararSemifinaisAsync(banco, servico);
        await servico.SalvarResultadoAsync(await ChaveamentoDeTeste.IdAsync(banco, "Semifinal 1"), 2, 1, null, null);
        await servico.SalvarResultadoAsync(await ChaveamentoDeTeste.IdAsync(banco, "Semifinal 2"), 1, 0, null, null);

        var final = await ChaveamentoDeTeste.JogoAsync(servico, Fase.Final);
        Assert.Equal(("GER", "BRA"), (final.Resumo.Mandante.CodigoFifa, final.Resumo.Visitante.CodigoFifa));
        return final.Id;
    }
}
