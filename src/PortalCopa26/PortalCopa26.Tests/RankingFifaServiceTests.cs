using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Tests;

/// <summary>Página Ranking: lista das seleções participantes com a posição oficial no ranking FIFA.</summary>
public class RankingFifaServiceTests
{
    private static async Task<IReadOnlyList<RankingParticipanteDto>> ParticipantesAsync()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        return await banco.CriarRanking().ObterParticipantesAsync();
    }

    [Fact]
    public async Task Participantes_48ComArgentinaPrimeiro()
    {
        var lista = await ParticipantesAsync();

        Assert.Equal(48, lista.Count);
        Assert.Equal(new RankingParticipanteDto(1, "Argentina", "ARG", 1877.72m, "J"), lista[0]);
    }

    [Fact]
    public async Task PosicaoOficialPreservada_BrasilECanada()
    {
        var lista = await ParticipantesAsync();

        Assert.Equal((6, "C"), lista.Where(p => p.CodigoFifa == "BRA").Select(p => (p.Posicao, p.Grupo)).Single());
        Assert.Equal(24, lista.Single(p => p.CodigoFifa == "CAN").Posicao);
    }

    [Fact]
    public async Task NaoClassificadaFicaDeFora_Italia()
    {
        var lista = await ParticipantesAsync();

        Assert.DoesNotContain(lista, p => p.Nome == "Itália");
    }

    [Fact]
    public async Task SemRanking_7UltimasEmOrdemAlfabeticaComGrupo()
    {
        var ultimas = (await ParticipantesAsync()).TakeLast(7).ToList();

        Assert.Equal(
            ["Arábia Saudita", "Bósnia e Herzegovina", "Cabo Verde", "Curaçao", "Gana", "Nova Zelândia", "Uzbequistão"],
            ultimas.Select(p => p.Nome));
        Assert.All(ultimas, p =>
        {
            Assert.Null(p.Posicao);
            Assert.Null(p.Pontos);
            Assert.False(string.IsNullOrEmpty(p.Grupo));
        });
    }

    [Fact]
    public async Task ComRanking_OrdemCrescenteDePosicao()
    {
        var posicoes = (await ParticipantesAsync()).Take(41).Select(p => p.Posicao!.Value).ToList();

        Assert.Equal(posicoes.Order(), posicoes);
    }

    [Fact]
    public async Task NomeDoCadastro_RDCongo()
    {
        var lista = await ParticipantesAsync();

        Assert.Equal("RD Congo", lista.Single(p => p.CodigoFifa == "COD").Nome);
    }
}
