using PortalCopa26.Models;

namespace PortalCopa26.Tests;

/// <summary>Página Seleções: serviço de seleções e texto das posições.</summary>
public class SelecaoServiceTests
{
    [Theory]
    [InlineData(Posicao.Goleiro, "Goleiro")]
    [InlineData(Posicao.Defensor, "Defensor")]
    [InlineData(Posicao.MeioCampista, "Meio-campista")]
    [InlineData(Posicao.Atacante, "Atacante")]
    public void ParaTexto_RetornaOTextoDeExibicao(Posicao posicao, string esperado) =>
        Assert.Equal(esperado, posicao.ParaTexto());

    [Fact]
    public async Task Selecoes_48EmOrdemAlfabeticaComAfricaDoSulPrimeiro()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var selecoes = await banco.CriarSelecoes().ObterSelecoesAsync();

        Assert.Equal(48, selecoes.Count);
        Assert.Equal("África do Sul", selecoes[0].Nome);
    }

    [Fact]
    public async Task Brasil_GrupoCTecnicoERanking()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var brasil = (await banco.CriarSelecoes().ObterSelecoesAsync()).Single(s => s.CodigoFifa == "BRA");

        Assert.Equal(("Brasil", "C", "Carlo Ancelotti", (int?)6), (brasil.Nome, brasil.Grupo, brasil.Tecnico, brasil.RankingFifa));
    }

    [Fact]
    public async Task NovaZelandia_SemRanking()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var nzl = (await banco.CriarSelecoes().ObterSelecoesAsync()).Single(s => s.CodigoFifa == "NZL");

        Assert.Null(nzl.RankingFifa);
    }

    [Fact]
    public async Task ElencoDaArgentina_26OrdenadoPorPosicaoENome()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var elenco = await banco.CriarSelecoes().ObterElencoAsync("ARG");

        Assert.Equal(26, elenco.Count);
        string[] ordem = ["Goleiro", "Defensor", "Meio-campista", "Atacante"];
        var indices = elenco.Select(j => Array.IndexOf(ordem, j.Posicao)).ToList();
        Assert.DoesNotContain(-1, indices);
        Assert.Equal(indices.Order(), indices);
        foreach (var posicao in elenco.GroupBy(j => j.Posicao))
        {
            var nomes = posicao.Select(j => j.Nome).ToList();
            Assert.Equal(nomes.Order(StringComparer.Create(new System.Globalization.CultureInfo("pt-BR"), true)), nomes);
        }
        Assert.Contains(elenco, j => j.Nome == "Lionel Messi" && j.Posicao == "Atacante");
    }

    [Fact]
    public async Task ElencoDoBrasil_27ComEdersonNaOrdemAlfabetica()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var elenco = await banco.CriarSelecoes().ObterElencoAsync("BRA");
        var meioCampo = elenco.Where(j => j.Posicao == "Meio-campista").Select(j => j.Nome).ToList();

        Assert.Equal(27, elenco.Count);
        // "Éderson" fica entre os nomes com "D" e os com "F", e não no fim da lista.
        var indice = meioCampo.IndexOf("Éderson");
        Assert.InRange(indice, 0, meioCampo.Count - 2);
        Assert.True(string.Compare(meioCampo[indice + 1], "F", StringComparison.Ordinal) >= 0);
        Assert.True(string.Compare(meioCampo[indice - 1], "E", StringComparison.Ordinal) < 0);
    }

    [Fact]
    public async Task CodigoInexistente_ElencoVazio()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        Assert.Empty(await banco.CriarSelecoes().ObterElencoAsync("XXX"));
    }
}
