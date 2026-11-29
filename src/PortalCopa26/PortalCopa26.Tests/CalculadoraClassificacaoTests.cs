using PortalCopa26.Services.Classificacao;

namespace PortalCopa26.Tests;

/// <summary>Núcleo neutro de classificação, sem banco e sem DTOs do simulador.</summary>
public class CalculadoraClassificacaoTests
{
    private static SelecaoClassificavel Sel(int id, string nome, int? ranking = null) =>
        new(id, nome, nome[..3].ToUpperInvariant(), ranking);

    private static PartidaClassificavel Partida(SelecaoClassificavel mandante, SelecaoClassificavel visitante, int golsM, int golsV) =>
        new(mandante.Id, visitante.Id, golsM, golsV);

    [Fact]
    public void ConfrontoDireto_DecideEntreDuasSelecoesEmpatadasEmTudo_ANTESDoRankingFifa()
    {
        // A e B empatam em pontos, saldo e gols marcados; A venceu B no confronto direto.
        // B tem a melhor posição no ranking FIFA: só o confronto direto pode colocar A na frente.
        var a = Sel(1, "Alfa", ranking: 50);
        var b = Sel(2, "Bravo", ranking: 1);
        var c = Sel(3, "Charlie", ranking: 10);
        var d = Sel(4, "Delta", ranking: 11);

        var partidas = new[]
        {
            Partida(a, b, 1, 0),
            Partida(c, a, 1, 0),
            Partida(a, d, 2, 0),
            Partida(b, c, 2, 0),
            Partida(b, d, 1, 0),
            Partida(c, d, 1, 0),
        };

        var linhas = CalculadoraClassificacao.ClassificarGrupo([a, b, c, d], partidas);

        Assert.Equal(["Alfa", "Bravo", "Charlie", "Delta"], linhas.Select(l => l.Selecao.Nome));
        Assert.Equal((6, 6), (linhas[0].Pontos, linhas[1].Pontos));
        Assert.Equal((2, 2), (linhas[0].Saldo, linhas[1].Saldo));
    }

    [Fact]
    public void EmpateTotal_DesfeitoPeloRankingFifa()
    {
        var espanha = Sel(1, "Espanha", ranking: 2);
        var brasil = Sel(2, "Brasil", ranking: 7);
        var uruguai = Sel(3, "Uruguai", ranking: 13);
        var arabia = Sel(4, "Arabia", ranking: null);

        var todas = new[]
        {
            Partida(espanha, brasil, 0, 0), Partida(espanha, uruguai, 0, 0), Partida(espanha, arabia, 0, 0),
            Partida(brasil, uruguai, 0, 0), Partida(brasil, arabia, 0, 0), Partida(uruguai, arabia, 0, 0),
        };

        var linhas = CalculadoraClassificacao.ClassificarGrupo([arabia, uruguai, brasil, espanha], todas);

        Assert.Equal(["Espanha", "Brasil", "Uruguai", "Arabia"], linhas.Select(l => l.Selecao.Nome));
    }

    [Fact]
    public void SelecaoSemPosicaoNoRanking_FicaAtrasDaRanqueadaEmpatada()
    {
        var semPosicao = Sel(1, "Semposicao", ranking: null);
        var ranqueada = Sel(2, "Ranqueada", ranking: 90);

        var linhas = CalculadoraClassificacao.ClassificarGrupo(
            [semPosicao, ranqueada],
            [Partida(semPosicao, ranqueada, 0, 0)]);

        Assert.Equal(["Ranqueada", "Semposicao"], linhas.Select(l => l.Selecao.Nome));
    }

    [Fact]
    public void SemPartidas_TodasAsLinhasZeradasNaOrdemDoRanking()
    {
        var linhas = CalculadoraClassificacao.ClassificarGrupo(
            [Sel(1, "Zulu", ranking: 5), Sel(2, "Alfa", ranking: 1)],
            []);

        Assert.All(linhas, l => Assert.Equal((0, 0, 0, 0), (l.Jogos, l.Pontos, l.GolsPro, l.GolsContra)));
        Assert.Equal(["Alfa", "Zulu"], linhas.Select(l => l.Selecao.Nome));
    }

    [Fact]
    public void Terceiros_MarcamOitoWildcardsEmOrdemDePontos()
    {
        // Doze terceiros com pontos decrescentes: os oito primeiros são wildcards.
        var terceiros = Enumerable.Range(0, 12)
            .Select(i =>
            {
                var selecao = Sel(100 + i, $"Terceiro{i:00}", ranking: i + 1);
                var linha = new LinhaClassificacao(3, selecao, 3, 1, 0, 2, 2, 2, 12 - i);
                return (((char)('A' + i)).ToString(), linha);
            })
            .ToList();

        var ranking = CalculadoraClassificacao.ClassificarTerceiros(terceiros);

        Assert.Equal(Enumerable.Range(1, 12), ranking.Select(t => t.Posicao));
        Assert.Equal(8, ranking.Count(t => t.Wildcard));
        Assert.All(ranking.Take(8), t => Assert.True(t.Wildcard));
        Assert.All(ranking.Skip(8), t => Assert.False(t.Wildcard));
    }
}
