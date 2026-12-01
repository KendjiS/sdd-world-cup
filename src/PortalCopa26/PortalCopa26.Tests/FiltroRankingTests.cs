using PortalCopa26.Components.Pages.Ranking;
using PortalCopa26.Components.Shared;

namespace PortalCopa26.Tests;

/// <summary>Busca da página Ranking, sobre a lista real do serviço, e formatação da pontuação.</summary>
public class FiltroRankingTests
{
    private static async Task<IReadOnlyList<RankingBuscavel>> ListaAsync()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        return FiltroRanking.Preparar(await banco.CriarRanking().ObterParticipantesAsync());
    }

    [Fact]
    public async Task BuscaSemAcento_Franca()
    {
        var resultado = FiltroRanking.Aplicar(await ListaAsync(), "franca");

        Assert.Equal([("FRA", (int?)3)], resultado.Select(r => (r.CodigoFifa, r.Posicao)));
    }

    [Fact]
    public async Task BuscaPorCodigo_SoBrasil()
    {
        var resultado = FiltroRanking.Aplicar(await ListaAsync(), "bra");

        Assert.Equal([("BRA", (int?)6)], resultado.Select(r => (r.CodigoFifa, r.Posicao)));
    }

    [Fact]
    public async Task SelecaoSemRanking_Gana()
    {
        var gana = Assert.Single(FiltroRanking.Aplicar(await ListaAsync(), "gana"));

        Assert.Equal(("GHA", (int?)null, (decimal?)null, "L"), (gana.CodigoFifa, gana.Posicao, gana.Pontos, gana.Grupo));
    }

    [Fact]
    public async Task NaoParticipante_Vazio()
    {
        Assert.Empty(FiltroRanking.Aplicar(await ListaAsync(), "italia"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TextoVazio_Todos48NaOrdemOriginal(string? texto)
    {
        var lista = await ListaAsync();

        Assert.Equal(lista.Select(i => i.Item), FiltroRanking.Aplicar(lista, texto));
        Assert.Equal(48, lista.Count);
    }

    [Theory]
    [InlineData(1877.72, "1.877,72")]
    [InlineData(1870.70, "1.870,70")]
    public void Pontos_FormatoPtBr(decimal valor, string esperado) =>
        Assert.Equal(esperado, FormatoPtBr.Pontos(valor));
}
