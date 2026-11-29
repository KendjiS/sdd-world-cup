using Microsoft.EntityFrameworkCore;
using PortalCopa26.Models;

namespace PortalCopa26.Tests;

/// <summary>Leitura compartilhada da fase de grupos sobre o banco do seed.</summary>
public class FaseGruposConsultaTests
{
    [Fact]
    public async Task LeGruposEJogosOficiais()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var dados = await banco.CriarFaseGrupos().ObterAsync();

        Assert.Equal(12, dados.Grupos.Count);
        Assert.Equal(48, dados.Grupos.Sum(g => g.Selecoes.Count));
        Assert.Equal(72, dados.Jogos.Count);
        Assert.All(dados.Jogos, j => Assert.Equal((null, null), (j.GolsMandante, j.GolsVisitante)));
    }

    [Fact]
    public async Task LeGolsOficiaisGravadosEmJogos()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var consulta = banco.CriarFaseGrupos();
        var antes = (await consulta.ObterAsync()).Jogos.First(j => j.Grupo == "C");

        await using (var contexto = banco.CriarContexto())
        {
            var jogo = await contexto.Jogos.SingleAsync(j => j.Id == antes.Id);
            jogo.GolsMandante = 2;
            jogo.GolsVisitante = 1;
            await contexto.SaveChangesAsync();
        }

        var depois = (await consulta.ObterAsync()).Jogos.Single(j => j.Id == antes.Id);
        Assert.Equal((2, 1), (depois.GolsMandante, depois.GolsVisitante));
    }

    [Fact]
    public async Task SeleçõesDoGrupoCTrazemPosicaoFifa()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var grupoC = (await banco.CriarFaseGrupos().ObterAsync()).Grupos.Single(g => g.Codigo == "C");

        Assert.Equal(4, grupoC.Selecoes.Count);
        Assert.Equal(6, grupoC.Selecoes.Single(s => s.CodigoFifa == "BRA").PosicaoRanking);
    }
}
