using PortalCopa26.Models.Dtos;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

public class ClassificacaoCalculadoraTests
{
    private static readonly Dictionary<int, PlacarSimuladoDto> SemPlacares = [];

    private static IReadOnlyList<LinhaClassificacaoDto> Classificar(string grupo, IReadOnlyDictionary<int, PlacarSimuladoDto> placares) =>
        ClassificacaoCalculadora.ClassificarGrupo(DadosOficiais.Grupo(grupo), DadosOficiais.JogosDo(grupo), placares);

    private static string[] Ordem(IReadOnlyList<LinhaClassificacaoDto> linhas) => linhas.Select(l => l.Selecao.Nome).ToArray();

    /// <summary>Placar no sentido mandante x visitante do jogo oficial, informado como "A golsA x golsB B".</summary>
    private static void Placar(Dictionary<int, PlacarSimuladoDto> placares, string a, int golsA, int golsB, string b)
    {
        var jogo = DadosOficiais.Jogo(a, b);
        placares[jogo.Id] = jogo.Mandante.CodigoFifa == a
            ? new PlacarSimuladoDto(golsA, golsB)
            : new PlacarSimuladoDto(golsB, golsA);
    }

    [Fact]
    public void DadosOficiais_TemDozeGruposESetentaEDoisJogos()
    {
        Assert.Equal(12, DadosOficiais.Grupos.Count);
        Assert.Equal(72, DadosOficiais.Jogos.Count);
        Assert.All(DadosOficiais.Grupos, g => Assert.Equal(6, DadosOficiais.JogosDo(g.Codigo).Count));
    }

    [Fact]
    public void GrupoSemPlacares_OrdenaPeloRankingFifa()
    {
        var linhas = Classificar("C", SemPlacares);

        Assert.Equal(["Brasil", "Marrocos", "Escócia", "Haiti"], Ordem(linhas));
        Assert.All(linhas, l => Assert.Equal((0, 0, 0, 0, 0, 0), (l.Jogos, l.Vitorias, l.Empates, l.Derrotas, l.GolsPro, l.Pontos)));
        Assert.Equal([1, 2, 3, 4], linhas.Select(l => l.Posicao));
    }

    [Fact]
    public void EstatisticasAposUmJogo()
    {
        var placares = new Dictionary<int, PlacarSimuladoDto>();
        Placar(placares, "BRA", 2, 1, "MAR");

        var linhas = Classificar("C", placares);
        var brasil = linhas.Single(l => l.Selecao.CodigoFifa == "BRA");
        var marrocos = linhas.Single(l => l.Selecao.CodigoFifa == "MAR");

        Assert.Equal((1, 1, 0, 0, 2, 1, 1, 3), (brasil.Jogos, brasil.Vitorias, brasil.Empates, brasil.Derrotas, brasil.GolsPro, brasil.GolsContra, brasil.Saldo, brasil.Pontos));
        Assert.Equal((1, 0, 0, 1, 1, 2, -1, 0), (marrocos.Jogos, marrocos.Vitorias, marrocos.Empates, marrocos.Derrotas, marrocos.GolsPro, marrocos.GolsContra, marrocos.Saldo, marrocos.Pontos));
        Assert.Equal("Brasil", linhas[0].Selecao.Nome);
    }

    [Fact]
    public void PlacarIncompleto_NaoConta()
    {
        var jogo = DadosOficiais.Jogo("BRA", "MAR");
        var placares = new Dictionary<int, PlacarSimuladoDto> { [jogo.Id] = new(3, null) };

        var linhas = Classificar("C", placares);

        Assert.All(linhas, l => Assert.Equal(0, l.Jogos));
        Assert.Equal(["Brasil", "Marrocos", "Escócia", "Haiti"], Ordem(linhas));
    }

    [Fact]
    public void EmpateDesfeitoPeloConfrontoDireto()
    {
        var placares = new Dictionary<int, PlacarSimuladoDto>();
        Placar(placares, "BRA", 0, 1, "MAR");
        Placar(placares, "HAI", 0, 0, "SCO");
        Placar(placares, "SCO", 1, 0, "MAR");
        Placar(placares, "BRA", 2, 0, "HAI");
        Placar(placares, "SCO", 0, 2, "BRA");
        Placar(placares, "MAR", 3, 0, "HAI");

        var linhas = Classificar("C", placares);

        Assert.Equal(["Marrocos", "Brasil", "Escócia", "Haiti"], Ordem(linhas));
        Assert.Equal((6, 3, 4), (linhas[0].Pontos, linhas[0].Saldo, linhas[0].GolsPro));
        Assert.Equal((6, 3, 4), (linhas[1].Pontos, linhas[1].Saldo, linhas[1].GolsPro));
        Assert.Equal(4, linhas[2].Pontos);
        Assert.Equal(1, linhas[3].Pontos);
    }

    [Fact]
    public void SelecoesSemRanking_FicamAtrasEmOrdemAlfabetica()
    {
        var linhas = Classificar("H", SemPlacares);

        Assert.Equal(["Espanha", "Uruguai", "Arábia Saudita", "Cabo Verde"], Ordem(linhas));
        Assert.Null(linhas[2].Selecao.PosicaoRanking);
        Assert.Null(linhas[3].Selecao.PosicaoRanking);
    }

    [Fact]
    public void Terceiros_DozeLinhasComOitoWildcards()
    {
        var resultado = ClassificacaoCalculadora.Calcular(DadosOficiais.Grupos, DadosOficiais.Jogos, SemPlacares);

        Assert.Equal(12, resultado.Terceiros.Count);
        Assert.Equal(8, resultado.Terceiros.Count(t => t.Wildcard));
        Assert.True(resultado.Terceiros.Take(8).All(t => t.Wildcard));
        Assert.Equal(12, resultado.Terceiros.Select(t => t.Grupo).Distinct().Count());
        Assert.Equal(8, resultado.Grupos.Count(g => g.TerceiroEhWildcard));
        Assert.Equal((0, 72), (resultado.JogosCompletos, resultado.TotalJogos));
        Assert.True(resultado.Provisorio);
        Assert.All(resultado.Grupos, g => Assert.True(g.Provisoria));

        // Sem placares, todos empatam e a ordem segue o ranking FIFA (sem posição por último).
        var posicoes = resultado.Terceiros.Select(t => t.Linha.Selecao.PosicaoRanking ?? int.MaxValue).ToList();
        Assert.Equal(posicoes.Order(), posicoes);
    }

    [Fact]
    public void Wildcard_MudaComPlacarDeOutroGrupo()
    {
        var antes = ClassificacaoCalculadora.Calcular(DadosOficiais.Grupos, DadosOficiais.Jogos, SemPlacares);
        var oitavo = antes.Terceiros[7];
        var nono = antes.Terceiros[8];
        Assert.True(oitavo.Wildcard);
        Assert.False(nono.Wildcard);

        // No grupo do 9º terceiro, cada seleção vence as que estão abaixo dela por 1 x 0:
        // o 3º colocado desse grupo termina com 3 pontos e passa à frente dos terceiros sem pontos.
        var forca = DadosOficiais.Grupo(nono.Grupo).Selecoes.Select((s, i) => (s.Id, i)).ToDictionary(x => x.Id, x => x.i);
        var placares = DadosOficiais.JogosDo(nono.Grupo).ToDictionary(
            j => j.Id,
            j => forca[j.Mandante.Id] < forca[j.Visitante.Id] ? new PlacarSimuladoDto(1, 0) : new PlacarSimuladoDto(0, 1));

        var depois = ClassificacaoCalculadora.Calcular(DadosOficiais.Grupos, DadosOficiais.Jogos, placares);

        Assert.Equal(nono.Grupo, depois.Terceiros[0].Grupo);
        Assert.Equal(3, depois.Terceiros[0].Linha.Pontos);
        Assert.True(depois.DoGrupo(nono.Grupo)!.TerceiroEhWildcard);
        Assert.False(depois.DoGrupo(oitavo.Grupo)!.TerceiroEhWildcard);
        Assert.False(depois.DoGrupo(nono.Grupo)!.Provisoria);
        Assert.Equal(8, depois.Terceiros.Count(t => t.Wildcard));
    }
}
