using Microsoft.EntityFrameworkCore;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>Página Grupos: classificação oficial lida de Jogos, sem depender das simulações.</summary>
public class GruposPaginaTests
{
    [Fact]
    public async Task GrupoSemResultados_TodasAsSelecoesZeradasNaOrdemDoRanking()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var grupoC = (await banco.CriarGrupos().ObterPaginaAsync()).Grupos.Single(g => g.Codigo == "C");

        // Grupo C do seed, ranking FIFA: Brasil 6º, Marrocos 7º, Escócia 42º, Haiti 63º.
        Assert.All(grupoC.Classificacao.Linhas, l => Assert.Equal((0, 0), (l.Jogos, l.Pontos)));
        Assert.Equal(["BRA", "MAR", "SCO", "HAI"], grupoC.Classificacao.Linhas.Select(l => l.Selecao.CodigoFifa));
        Assert.True(grupoC.Classificacao.Provisoria);
    }

    [Fact]
    public async Task ResultadoOficialGravado_DaTresPontosAoVencedor()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();
        await GravarAsync(banco, grupos, "BRA", 2, "MAR", 1);

        var linhas = (await grupos.ObterPaginaAsync()).Grupos.Single(g => g.Codigo == "C").Classificacao.Linhas;

        Assert.Equal((3, 0), (linhas.Single(l => l.Selecao.CodigoFifa == "BRA").Pontos, linhas.Single(l => l.Selecao.CodigoFifa == "MAR").Pontos));
    }

    [Fact]
    public async Task PlacaresSimulados_NaoAlteramAClassificacaoOficial()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();
        var simulador = banco.CriarServico();

        foreach (var jogo in (await grupos.ObterPaginaAsync()).Grupos.Single(g => g.Codigo == "C").Jogos)
        {
            await simulador.SalvarPlacarAsync(jogo.Id, 3, 0);
        }

        var grupoC = (await grupos.ObterPaginaAsync()).Grupos.Single(g => g.Codigo == "C");

        Assert.All(grupoC.Classificacao.Linhas, l => Assert.Equal(0, l.Pontos));
        Assert.Equal(4, grupoC.Classificacao.Linhas.Count);
        Assert.True(grupoC.Classificacao.Provisoria);
    }

    [Fact]
    public async Task ConfrontoDireto_DecideEmpateEmPontosSaldoEGolsMarcados()
    {
        // Brasil e Marrocos terminam com 6 pontos, saldo +3 e 4 gols marcados cada.
        // Marrocos venceu o confronto direto, então fica à frente mesmo com o Brasil melhor no ranking FIFA.
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();

        await GravarAsync(banco, grupos, "BRA", 0, "MAR", 1);
        await GravarAsync(banco, grupos, "HAI", 1, "SCO", 0);
        await GravarAsync(banco, grupos, "SCO", 0, "MAR", 3);
        await GravarAsync(banco, grupos, "BRA", 2, "HAI", 0);
        await GravarAsync(banco, grupos, "SCO", 0, "BRA", 2);
        await GravarAsync(banco, grupos, "MAR", 0, "HAI", 1);

        var linhas = (await grupos.ObterPaginaAsync()).Grupos.Single(g => g.Codigo == "C").Classificacao.Linhas;

        Assert.Equal(["MAR", "BRA", "HAI", "SCO"], linhas.Select(l => l.Selecao.CodigoFifa));
        Assert.Equal((6, 6), (linhas[0].Pontos, linhas[1].Pontos));
    }

    /// <summary>Grava o resultado oficial de um jogo entre as duas seleções, em qualquer ordem de mando.</summary>
    private static async Task GravarAsync(BancoDeTeste banco, GrupoService grupos, string codigoA, int golsA, string codigoB, int golsB)
    {
        var jogos = (await grupos.ObterPaginaAsync()).Grupos.SelectMany(g => g.Jogos);
        var jogo = jogos.Single(j =>
            (j.Mandante.CodigoFifa == codigoA && j.Visitante.CodigoFifa == codigoB)
            || (j.Mandante.CodigoFifa == codigoB && j.Visitante.CodigoFifa == codigoA));

        var mandanteEhA = jogo.Mandante.CodigoFifa == codigoA;
        var (golsMandante, golsVisitante) = mandanteEhA ? (golsA, golsB) : (golsB, golsA);

        await using var contexto = banco.CriarContexto();
        var entidade = await contexto.Jogos.SingleAsync(j => j.Id == jogo.Id);
        entidade.GolsMandante = golsMandante;
        entidade.GolsVisitante = golsVisitante;
        await contexto.SaveChangesAsync();
    }
}
