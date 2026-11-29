using PortalCopa26.Components.Pages.Selecoes;

namespace PortalCopa26.Tests;

/// <summary>Busca e filtro por grupo da página Seleções, sobre a lista real do serviço.</summary>
public class FiltroSelecoesTests
{
    [Theory]
    [InlineData("escocia", null, new[] { "SCO" })]
    [InlineData("ESCÓCIA", null, new[] { "SCO" })]
    [InlineData("brasil", "J", new string[0])]
    public async Task Aplicar_FiltraPorTextoEGrupo(string texto, string? grupo, string[] esperados)
    {
        var lista = await ListaAsync();

        Assert.Equal(esperados, FiltroSelecoes.Aplicar(lista, texto, grupo).Select(s => s.CodigoFifa));
    }

    [Fact]
    public async Task BuscaPorCodigo_IncluiBrasil()
    {
        var resultado = FiltroSelecoes.Aplicar(await ListaAsync(), "bra", null);

        Assert.Contains(resultado, s => s.CodigoFifa == "BRA");
    }

    [Fact]
    public async Task GrupoC_QuatroSelecoesComBrasil()
    {
        var resultado = FiltroSelecoes.Aplicar(await ListaAsync(), "", "C");

        Assert.Equal(4, resultado.Count);
        Assert.Contains(resultado, s => s.CodigoFifa == "BRA");
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("   ", null)]
    public async Task SemTextoESemGrupo_48(string? texto, string? grupo) =>
        Assert.Equal(48, FiltroSelecoes.Aplicar(await ListaAsync(), texto, grupo).Count);

    [Theory]
    [InlineData("África do Sul", "africa do sul")]
    [InlineData("  Côte  ", "cote")]
    [InlineData(null, "")]
    public void Normalizar_RemoveAcentosEMaiusculas(string? texto, string esperado) =>
        Assert.Equal(esperado, FiltroSelecoes.Normalizar(texto));

    private static async Task<IReadOnlyList<SelecaoBuscavel>> ListaAsync()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        return FiltroSelecoes.Preparar(await banco.CriarSelecoes().ObterSelecoesAsync());
    }
}
