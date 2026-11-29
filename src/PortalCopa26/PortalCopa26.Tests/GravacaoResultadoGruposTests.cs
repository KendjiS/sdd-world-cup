using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>Gravação de resultados oficiais da fase de grupos pelo GrupoService.</summary>
public class GravacaoResultadoGruposTests
{
    [Fact]
    public async Task GravaAtualizaERemoveResultadoOficial()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();
        var jogoId = await PrimeiroJogoDoGrupoCAsync(banco);

        await grupos.SalvarResultadoAsync(jogoId, 2, 1);
        Assert.Equal((2, 1), await LerGolsAsync(banco, jogoId));

        await grupos.SalvarResultadoAsync(jogoId, 3, 1);
        Assert.Equal((3, 1), await LerGolsAsync(banco, jogoId));

        await grupos.SalvarResultadoAsync(jogoId, null, null);
        Assert.Equal((null, null), await LerGolsAsync(banco, jogoId));
    }

    [Theory]
    [InlineData(31, 0)]
    [InlineData(0, 31)]
    [InlineData(-1, 0)]
    public async Task RejeitaPlacarForaDeZeroATrinta(int golsMandante, int golsVisitante)
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();
        var jogoId = await PrimeiroJogoDoGrupoCAsync(banco);

        await Assert.ThrowsAsync<ArgumentException>(() => grupos.SalvarResultadoAsync(jogoId, golsMandante, golsVisitante));
        Assert.Equal((null, null), await LerGolsAsync(banco, jogoId));
    }

    [Theory]
    [InlineData(2, null)]
    [InlineData(null, 1)]
    public async Task RejeitaLadoUnico(int? golsMandante, int? golsVisitante)
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();
        var jogoId = await PrimeiroJogoDoGrupoCAsync(banco);

        await Assert.ThrowsAsync<ArgumentException>(() => grupos.SalvarResultadoAsync(jogoId, golsMandante, golsVisitante));
        Assert.Equal((null, null), await LerGolsAsync(banco, jogoId));
    }

    [Fact]
    public async Task RejeitaJogoDeMataMata()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();

        int jogoMataMataId;
        await using (var contexto = banco.CriarContexto())
        {
            jogoMataMataId = await contexto.Jogos.Where(j => j.Fase != Fase.Grupos).Select(j => j.Id).FirstAsync();
        }

        await Assert.ThrowsAsync<KeyNotFoundException>(() => grupos.SalvarResultadoAsync(jogoMataMataId, 1, 0));
        Assert.Equal((null, null), await LerGolsAsync(banco, jogoMataMataId));
    }

    [Fact]
    public async Task GravacaoAlteraSomenteOJogoIndicado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var grupos = banco.CriarGrupos();
        var simulador = banco.CriarServico();

        int jogoId, outroJogoId, simuladoId;
        await using (var contexto = banco.CriarContexto())
        {
            var grupoC = await contexto.Jogos.Where(j => j.Fase == Fase.Grupos && j.Grupo!.Codigo == "C")
                .OrderBy(j => j.Numero).Select(j => j.Id).ToListAsync();
            jogoId = grupoC[0];
            outroJogoId = grupoC[1];
            simuladoId = grupoC[2];
        }

        // Um placar simulado em outro jogo do grupo não pode mudar com a gravação oficial.
        await simulador.SalvarPlacarAsync(simuladoId, 4, 4);
        var antesOutros = await LerTodosOsGolsAsync(banco);
        var antesSimulacao = await LerSimulacaoAsync(banco);

        await grupos.SalvarResultadoAsync(jogoId, 1, 0);

        var depoisOutros = await LerTodosOsGolsAsync(banco);
        Assert.Equal(antesOutros.Count, depoisOutros.Count);
        Assert.Equal(antesOutros[jogoId], (null, null));
        Assert.Equal((1, 0), depoisOutros[jogoId]);
        Assert.Equal(
            antesOutros.Where(kv => kv.Key != jogoId).OrderBy(kv => kv.Key).Select(kv => kv.Value),
            depoisOutros.Where(kv => kv.Key != jogoId).OrderBy(kv => kv.Key).Select(kv => kv.Value));
        Assert.Equal(antesSimulacao, await LerSimulacaoAsync(banco));
        Assert.Equal((null, null), depoisOutros[outroJogoId]);
    }

    [Fact]
    public async Task BancoIndisponivel_GravacaoFalhaSemAlterarNada()
    {
        // Simula o banco indisponível: a leitura e a gravação não conseguem abrir contexto.
        var grupos = new GrupoService(new FabricaIndisponivel());

        await Assert.ThrowsAsync<InvalidOperationException>(() => grupos.SalvarResultadoAsync(1, 2, 1));
    }

    private sealed class FabricaIndisponivel : IDbContextFactory<PortalCopaDbContext>
    {
        public PortalCopaDbContext CreateDbContext() => throw new InvalidOperationException("Banco indisponível (teste).");

        public Task<PortalCopaDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Banco indisponível (teste).");
    }

    private static async Task<int> PrimeiroJogoDoGrupoCAsync(BancoDeTeste banco)
    {
        await using var contexto = banco.CriarContexto();
        return await contexto.Jogos
            .Where(j => j.Fase == Fase.Grupos && j.Grupo!.Codigo == "C")
            .OrderBy(j => j.Numero)
            .Select(j => j.Id)
            .FirstAsync();
    }

    private static async Task<(int? Mandante, int? Visitante)> LerGolsAsync(BancoDeTeste banco, int jogoId)
    {
        await using var contexto = banco.CriarContexto();
        var jogo = await contexto.Jogos.AsNoTracking().SingleAsync(j => j.Id == jogoId);
        return (jogo.GolsMandante, jogo.GolsVisitante);
    }

    private static async Task<Dictionary<int, (int? Mandante, int? Visitante)>> LerTodosOsGolsAsync(BancoDeTeste banco)
    {
        await using var contexto = banco.CriarContexto();
        return await contexto.Jogos.AsNoTracking()
            .ToDictionaryAsync(j => j.Id, j => (j.GolsMandante, j.GolsVisitante));
    }

    private static async Task<List<(int JogoId, int Mandante, int Visitante)>> LerSimulacaoAsync(BancoDeTeste banco)
    {
        await using var contexto = banco.CriarContexto();
        return await contexto.SimulacaoJogos.AsNoTracking()
            .OrderBy(s => s.Id)
            .Select(s => new ValueTuple<int, int, int>(s.JogoId, s.GolsMandante, s.GolsVisitante))
            .ToListAsync();
    }
}
