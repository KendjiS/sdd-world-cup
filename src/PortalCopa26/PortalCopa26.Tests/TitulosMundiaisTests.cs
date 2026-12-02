using PortalCopa26.Components.Pages.Final;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>Títulos mundiais anteriores a 2026 (fonte: ./fontes/copa2026_titulos_mundiais.txt, via titulos_mundiais.json).</summary>
public class TitulosMundiaisTests
{
    private readonly TitulosMundiais _titulos = new();

    [Theory]
    [InlineData("BRA", 5)]
    [InlineData("GER", 4)]
    [InlineData("ESP", 1)]
    [InlineData("JPN", 0)]
    public void Anteriores_PorSelecao(string codigo, int esperado) =>
        Assert.Equal(esperado, _titulos.Anteriores(codigo));

    [Fact]
    public void Brasil_AnosDosTitulos() =>
        Assert.Equal([1958, 1962, 1970, 1994, 2002], _titulos.AnosPorSelecao["BRA"]);

    [Fact]
    public void Total_22CopasSemAnoRepetido()
    {
        var anos = _titulos.AnosPorSelecao.Values.SelectMany(a => a).ToList();

        Assert.Equal(22, anos.Count);
        Assert.Equal(22, anos.Distinct().Count());
        Assert.Equal(1930, anos.Min());
        Assert.Equal(2022, anos.Max());
    }

    [Theory]
    [InlineData(1, "1 título mundial")]
    [InlineData(2, "2 títulos mundiais")]
    [InlineData(6, "6 títulos mundiais")]
    public void TextoDoPainel_SingularEPlural(int quantidade, string esperado) =>
        Assert.Equal(esperado, CampeaoPainel.TextoTitulos(quantidade));

    [Fact]
    public void ArquivoAusente_Excecao()
    {
        var pasta = Directory.CreateTempSubdirectory("portalcopa-sem-titulos").FullName;
        try
        {
            var erro = Assert.Throws<FileNotFoundException>(() => new TitulosMundiais(pasta));
            Assert.Contains(TitulosMundiais.NomeArquivo, erro.Message);
        }
        finally
        {
            Directory.Delete(pasta, recursive: true);
        }
    }
}
