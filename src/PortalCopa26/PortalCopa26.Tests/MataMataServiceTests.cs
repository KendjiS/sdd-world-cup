using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;
using PortalCopa26.Services;
using PortalCopa26.Services.MataMata;

namespace PortalCopa26.Tests;

/// <summary>Consulta e gravação de resultados oficiais do mata-mata (MataMataService).</summary>
public class MataMataServiceTests
{
    // ---- Consulta (4.1) ----

    [Fact]
    public async Task SegundaFase_16JogosEmOrdemCronologica()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var jogos = (await banco.CriarMataMata().ObterFaseAsync(Fase.SegundaFase)).SelectMany(d => d.Jogos).ToList();

        Assert.Equal(16, jogos.Count);
        Assert.Equal(jogos.Select(j => j.Resumo.DataHoraBrasilia).Order(), jogos.Select(j => j.Resumo.DataHoraBrasilia));
        Assert.All(jogos, j => Assert.True(j.Editavel));
        var sf9 = jogos.Single(j => j.Resumo.Rotulo == "Segundafase 9");
        Assert.Equal(("Brasil", "Japão"), (sf9.Resumo.Mandante.Nome, sf9.Resumo.Visitante.Nome));
    }

    [Fact]
    public async Task Oitavas5_MandanteVemDoVencedorDaSegundafase9()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();

        var antes = await OitavasAsync(servico, "Oitavas 5");
        Assert.Equal("Venc. Segundafase 9", antes.Resumo.Mandante.Nome);
        Assert.False(antes.Resumo.Mandante.Definido);
        Assert.False(antes.Editavel);

        // Grava direto no banco: a consulta não depende do registro de resultados.
        await using (var db = banco.CriarContexto())
        {
            await db.Jogos.Where(j => j.Rotulo == "Segundafase 9")
                .ExecuteUpdateAsync(s => s.SetProperty(j => j.GolsMandante, 2).SetProperty(j => j.GolsVisitante, 0));
        }

        var depois = await OitavasAsync(servico, "Oitavas 5");
        Assert.Equal("BRA", depois.Resumo.Mandante.CodigoFifa);
        Assert.Equal("Venc. Segundafase 10", depois.Resumo.Visitante.Nome);
    }

    [Fact]
    public async Task Oitavas_8JogosNoPeriodoDe4a7DeJulho()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var dias = await banco.CriarMataMata().ObterFaseAsync(Fase.Oitavas);

        Assert.Equal(8, dias.Sum(d => d.Jogos.Count));
        Assert.Equal(new DateOnly(2026, 7, 4), dias[0].Data);
        Assert.Equal(new DateOnly(2026, 7, 7), dias[^1].Data);
    }

    // ---- Validação (4.2) ----

    [Fact]
    public async Task ResultadoComVencedorNosGols_GravadoSemPenaltis()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        var id = await IdAsync(banco, "Segundafase 2");

        await servico.SalvarResultadoAsync(id, 2, 1, null, null);

        var jogo = await JogoFaseAsync(servico, Fase.SegundaFase, "Segundafase 2");
        Assert.Equal((2, 1), (jogo.GolsMandante, jogo.GolsVisitante));
        Assert.False(jogo.DecididoNosPenaltis);
        Assert.Equal(LadoJogo.Mandante, jogo.LadoVencedor);
    }

    [Fact]
    public async Task EmpateComPenaltis_VencedorNosPenaltis()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Segundafase 9"), 1, 1, 4, 5);

        Assert.Equal("JPN", (await OitavasAsync(servico, "Oitavas 5")).Resumo.Mandante.CodigoFifa);
    }

    [Theory]
    [InlineData(1, 1, null, null, MensagensMataMata.PenaltisObrigatorios)]
    [InlineData(1, 1, 4, 4, MensagensMataMata.PenaltisEmpatados)]
    [InlineData(2, 1, 4, 3, MensagensMataMata.PenaltisSemEmpate)]
    [InlineData(2, null, null, null, MensagensMataMata.GolsParciais)]
    [InlineData(1, 1, 5, null, MensagensMataMata.PenaltisParciais)]
    [InlineData(31, 0, null, null, "Informe de 0 a 30.")]
    [InlineData(-1, 0, null, null, "Informe de 0 a 30.")]
    [InlineData(1, 1, 31, 0, "Informe de 0 a 30.")]
    [InlineData(1, 1, 4, 0, MensagensMataMata.PenaltisImpossiveis)]
    [InlineData(1, 1, 5, 2, MensagensMataMata.PenaltisImpossiveis)]
    [InlineData(1, 1, 7, 5, MensagensMataMata.PenaltisImpossiveis)]
    [InlineData(1, 1, 0, 4, MensagensMataMata.PenaltisImpossiveis)]
    public async Task EntradaInvalida_NadaGravado(int? gm, int? gv, int? pm, int? pv, string mensagem)
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var id = await IdAsync(banco, "Segundafase 2");

        var erro = await Assert.ThrowsAsync<ArgumentException>(
            () => banco.CriarMataMata().SalvarResultadoAsync(id, gm, gv, pm, pv));

        Assert.Equal(mensagem, erro.Message);
        Assert.Equal((null, null), await GolsAsync(banco, "Segundafase 2"));
    }

    [Theory]
    [InlineData(3, 0, LadoJogo.Mandante)]
    [InlineData(4, 1, LadoJogo.Mandante)]
    [InlineData(5, 3, LadoJogo.Mandante)]
    [InlineData(5, 4, LadoJogo.Mandante)]
    [InlineData(8, 7, LadoJogo.Mandante)]
    [InlineData(0, 3, LadoJogo.Visitante)]
    [InlineData(4, 5, LadoJogo.Visitante)]
    [InlineData(7, 8, LadoJogo.Visitante)]
    public async Task PenaltisPossiveis_Gravados(int pm, int pv, LadoJogo vencedor)
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        var id = await IdAsync(banco, "Segundafase 2");

        await servico.SalvarResultadoAsync(id, 1, 1, pm, pv);

        var jogo = await JogoFaseAsync(servico, Fase.SegundaFase, "Segundafase 2");
        Assert.Equal((1, 1), (jogo.GolsMandante, jogo.GolsVisitante));
        Assert.True(jogo.DecididoNosPenaltis);
        Assert.Equal(vencedor, jogo.LadoVencedor);
    }

    [Fact]
    public async Task ConfrontoIndefinido_Rejeitado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var erro = await Assert.ThrowsAsync<InvalidOperationException>(
            () => banco.CriarMataMata().SalvarResultadoAsync(IdSync(banco, "Oitavas 1"), 1, 0, null, null));

        Assert.Equal(MensagensMataMata.ConfrontoIndefinido, erro.Message);
        Assert.Equal((null, null), await GolsAsync(banco, "Oitavas 1"));
    }

    [Theory]
    [InlineData("Terceiro lugar")]
    [InlineData("Final")]
    public async Task FaseForaDoRegistro_Rejeitada(string rotulo)
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => banco.CriarMataMata().SalvarResultadoAsync(IdSync(banco, rotulo), 1, 0, null, null));
    }

    [Fact]
    public async Task JogoDaFaseDeGrupos_Rejeitado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();
        var id = await db.Jogos.Where(j => j.Fase == Fase.Grupos).Select(j => j.Id).FirstAsync();

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => banco.CriarMataMata().SalvarResultadoAsync(id, 1, 0, null, null));
    }

    [Fact]
    public async Task RemoverResultado_JogoSemVencedor()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        var id = await IdAsync(banco, "Segundafase 2");
        await servico.SalvarResultadoAsync(id, 1, 1, 3, 2);

        await servico.SalvarResultadoAsync(id, null, null, null, null);

        var jogo = await JogoFaseAsync(servico, Fase.SegundaFase, "Segundafase 2");
        Assert.False(jogo.TemResultado);
        Assert.Null(jogo.PenaltisMandante);
        Assert.Null(jogo.LadoVencedor);
    }

    // ---- Propagação (4.3) ----

    [Fact]
    public async Task VencedorAlterado_LimpaOitavas5()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararOitavas5ComResultadoAsync(banco, servico);

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Segundafase 9"), 0, 1, null, null);

        var oitavas5 = await OitavasAsync(servico, "Oitavas 5");
        Assert.Equal("JPN", oitavas5.Resumo.Mandante.CodigoFifa);
        Assert.False(oitavas5.TemResultado);
    }

    [Fact]
    public async Task PlacarAlteradoComMesmoVencedor_MantemOitavas5()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararOitavas5ComResultadoAsync(banco, servico);

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Segundafase 9"), 3, 1, null, null);

        Assert.Equal((2, 2), await GolsAsync(banco, "Oitavas 5"));
        Assert.Equal((5, 4), await PenaltisAsync(banco, "Oitavas 5"));
    }

    [Fact]
    public async Task ResultadoDeOrigemRemovido_LimpaOitavas5()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararOitavas5ComResultadoAsync(banco, servico);

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Segundafase 9"), null, null, null, null);

        var oitavas5 = await OitavasAsync(servico, "Oitavas 5");
        Assert.Equal("Venc. Segundafase 9", oitavas5.Resumo.Mandante.Nome);
        Assert.False(oitavas5.TemResultado);
        Assert.Equal((null, null), await PenaltisAsync(banco, "Oitavas 5"));
    }

    [Fact]
    public async Task GravacaoNaoTocaSimulacoes()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using (var db = banco.CriarContexto())
        {
            var jogoGrupo = await db.Jogos.Where(j => j.Fase == Fase.Grupos).Select(j => j.Id).FirstAsync();
            await banco.CriarServico().SalvarPlacarAsync(jogoGrupo, 1, 0);
        }

        var antes = await SimulacoesAsync(banco);
        var servico = banco.CriarMataMata();
        await PrepararOitavas5ComResultadoAsync(banco, servico);
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Segundafase 9"), 0, 1, null, null);

        Assert.Equal(antes, await SimulacoesAsync(banco));
    }

    [Fact]
    public async Task FalhaNoSaveChanges_NaoAlteraJogoNemDependentes()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararOitavas5ComResultadoAsync(banco, servico);
        var sf9 = await IdAsync(banco, "Segundafase 9");

        var comFalha = banco.CriarMataMata(new FalhaAoGravar());
        await Assert.ThrowsAsync<DbUpdateException>(() => comFalha.SalvarResultadoAsync(sf9, 0, 1, null, null));

        Assert.Equal((2, 0), await GolsAsync(banco, "Segundafase 9"));
        Assert.Equal((2, 2), await GolsAsync(banco, "Oitavas 5"));
        Assert.Equal((5, 4), await PenaltisAsync(banco, "Oitavas 5"));
    }

    // ---- Quartas e Semifinais ----

    [Fact]
    public async Task Quartas_4JogosComVagasDasOitavas()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var dias = await banco.CriarMataMata().ObterFaseAsync(Fase.Quartas);
        var jogos = dias.SelectMany(d => d.Jogos).ToList();

        Assert.Equal(4, jogos.Count);
        Assert.Equal(new DateOnly(2026, 7, 9), dias[0].Data);
        Assert.Equal(new DateOnly(2026, 7, 11), dias[^1].Data);
        var quartas1 = jogos.Single(j => j.Resumo.Rotulo == "Quartas 1");
        Assert.Equal(("Venc. Oitavas 1", "Venc. Oitavas 2"), (quartas1.Resumo.Mandante.Nome, quartas1.Resumo.Visitante.Nome));
        Assert.All(jogos, j => Assert.False(j.Editavel));
    }

    [Fact]
    public async Task Semifinais_2JogosComVagasDasQuartas()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        var dias = await banco.CriarMataMata().ObterFaseAsync(Fase.Semifinal);
        var jogos = dias.SelectMany(d => d.Jogos).ToList();

        Assert.Equal(2, jogos.Count);
        Assert.Equal(new DateOnly(2026, 7, 14), dias[0].Data);
        Assert.Equal(new DateOnly(2026, 7, 15), dias[^1].Data);
        var semifinal2 = jogos.Single(j => j.Resumo.Rotulo == "Semifinal 2");
        Assert.Equal(("Venc. Quartas 3", "Venc. Quartas 4"), (semifinal2.Resumo.Mandante.Nome, semifinal2.Resumo.Visitante.Nome));
    }

    [Fact]
    public async Task ResultadoNasQuartasENaSemifinal_GravadoEPropagado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararSemifinal1Async(banco, servico);

        // Quartas 1: 2x1 com a prorrogação somada, sem pênaltis. Quartas 2: 1x1, 5x4 nos pênaltis.
        var quartas1 = await JogoFaseAsync(servico, Fase.Quartas, "Quartas 1");
        var quartas2 = await JogoFaseAsync(servico, Fase.Quartas, "Quartas 2");
        Assert.Equal((2, 1), (quartas1.GolsMandante, quartas1.GolsVisitante));
        Assert.False(quartas1.DecididoNosPenaltis);
        Assert.Equal(LadoJogo.Mandante, quartas1.LadoVencedor);
        Assert.True(quartas2.DecididoNosPenaltis);
        Assert.Equal(LadoJogo.Mandante, quartas2.LadoVencedor);

        var semifinal1 = await JogoFaseAsync(servico, Fase.Semifinal, "Semifinal 1");
        Assert.Equal(quartas1.Resumo.Mandante.CodigoFifa, semifinal1.Resumo.Mandante.CodigoFifa);
        Assert.Equal(quartas2.Resumo.Mandante.CodigoFifa, semifinal1.Resumo.Visitante.CodigoFifa);
        Assert.True(semifinal1.Editavel);

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Semifinal 1"), 1, 1, 4, 5);

        var semifinal1Encerrada = await JogoFaseAsync(servico, Fase.Semifinal, "Semifinal 1");
        Assert.True(semifinal1Encerrada.DecididoNosPenaltis);
        Assert.Equal(LadoJogo.Visitante, semifinal1Encerrada.LadoVencedor);
    }

    [Fact]
    public async Task VencedorDasOitavasAlterado_LimpaQuartasESemifinalEmCascata()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararSemifinal1Async(banco, servico);
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Semifinal 1"), 2, 0, null, null);
        var oitavas1 = await OitavasAsync(servico, "Oitavas 1");

        await servico.SalvarResultadoAsync(oitavas1.Id, 0, 1, null, null);

        var quartas1 = await JogoFaseAsync(servico, Fase.Quartas, "Quartas 1");
        Assert.Equal(oitavas1.Resumo.Visitante.CodigoFifa, quartas1.Resumo.Mandante.CodigoFifa);
        Assert.Equal((null, null), await GolsAsync(banco, "Quartas 1"));
        var semifinal1 = await JogoFaseAsync(servico, Fase.Semifinal, "Semifinal 1");
        Assert.Equal("Venc. Quartas 1", semifinal1.Resumo.Mandante.Nome);
        Assert.False(semifinal1.Resumo.Mandante.Definido);
        Assert.Equal((null, null), await GolsAsync(banco, "Semifinal 1"));
    }

    [Fact]
    public async Task PlacarDaQuartaAlteradoComMesmoVencedor_MantemSemifinal()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararSemifinal1Async(banco, servico);
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Semifinal 1"), 2, 0, null, null);

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Quartas 1"), 3, 0, null, null);

        Assert.Equal((2, 0), await GolsAsync(banco, "Semifinal 1"));
    }

    [Fact]
    public async Task ResultadoDaQuartaRemovido_VoltaPlaceholderSoDoLadoAfetado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarMataMata();
        await PrepararSemifinal1Async(banco, servico);
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Semifinal 1"), 2, 0, null, null);
        var vencedorQuartas2 = (await JogoFaseAsync(servico, Fase.Quartas, "Quartas 2")).Resumo.Mandante.CodigoFifa;

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Quartas 1"), null, null, null, null);

        var quartas1 = await JogoFaseAsync(servico, Fase.Quartas, "Quartas 1");
        Assert.True(quartas1.Editavel);
        Assert.False(quartas1.TemResultado);
        var semifinal1 = await JogoFaseAsync(servico, Fase.Semifinal, "Semifinal 1");
        Assert.Equal("Venc. Quartas 1", semifinal1.Resumo.Mandante.Nome);
        Assert.Equal(vencedorQuartas2, semifinal1.Resumo.Visitante.CodigoFifa);
        Assert.Equal((null, null), await GolsAsync(banco, "Semifinal 1"));
    }

    // ---- Apoio ----

    /// <summary>
    /// Define a "Semifinal 1" pelo próprio registro: mandantes vencem 1x0 em "Segundafase 1" a "Segundafase 8" e
    /// em "Oitavas 1" a "Oitavas 4"; "Quartas 1" termina 2x1 (prorrogação somada) e "Quartas 2", 1x1 com 5x4 nos pênaltis.
    /// </summary>
    private static async Task PrepararSemifinal1Async(BancoDeTeste banco, MataMataService servico)
    {
        foreach (var rotulo in Enumerable.Range(1, 8).Select(n => $"Segundafase {n}")
                     .Concat(Enumerable.Range(1, 4).Select(n => $"Oitavas {n}")))
        {
            await servico.SalvarResultadoAsync(await IdAsync(banco, rotulo), 1, 0, null, null);
        }

        await servico.SalvarResultadoAsync(await IdAsync(banco, "Quartas 1"), 2, 1, null, null);
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Quartas 2"), 1, 1, 5, 4);
    }

    /// <summary>BRA 2x0 JPN (SF9), CIV 1x0 NOR (SF10) e Oitavas 5 = BRA 2x2 CIV, 5x4 nos pênaltis.</summary>
    private static async Task PrepararOitavas5ComResultadoAsync(BancoDeTeste banco, MataMataService servico)
    {
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Segundafase 9"), 2, 0, null, null);
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Segundafase 10"), 1, 0, null, null);
        await servico.SalvarResultadoAsync(await IdAsync(banco, "Oitavas 5"), 2, 2, 5, 4);
        Assert.Equal((2, 2), await GolsAsync(banco, "Oitavas 5"));
    }

    private static async Task<JogoMataMataDto> OitavasAsync(IMataMataService servico, string rotulo) =>
        await JogoFaseAsync(servico, Fase.Oitavas, rotulo);

    private static async Task<JogoMataMataDto> JogoFaseAsync(IMataMataService servico, Fase fase, string rotulo) =>
        (await servico.ObterFaseAsync(fase)).SelectMany(d => d.Jogos).Single(j => j.Resumo.Rotulo == rotulo);

    private static async Task<int> IdAsync(BancoDeTeste banco, string rotulo)
    {
        await using var db = banco.CriarContexto();
        return await db.Jogos.Where(j => j.Rotulo == rotulo).Select(j => j.Id).SingleAsync();
    }

    private static int IdSync(BancoDeTeste banco, string rotulo) => IdAsync(banco, rotulo).GetAwaiter().GetResult();

    private static async Task<(int?, int?)> GolsAsync(BancoDeTeste banco, string rotulo)
    {
        await using var db = banco.CriarContexto();
        var j = await db.Jogos.AsNoTracking().SingleAsync(x => x.Rotulo == rotulo);
        return (j.GolsMandante, j.GolsVisitante);
    }

    private static async Task<(int?, int?)> PenaltisAsync(BancoDeTeste banco, string rotulo)
    {
        await using var db = banco.CriarContexto();
        var j = await db.Jogos.AsNoTracking().SingleAsync(x => x.Rotulo == rotulo);
        return (j.PenaltisMandante, j.PenaltisVisitante);
    }

    private static async Task<List<(int, int, int, int)>> SimulacoesAsync(BancoDeTeste banco)
    {
        await using var db = banco.CriarContexto();
        return (await db.SimulacaoJogos.AsNoTracking().OrderBy(s => s.Id).ToListAsync())
            .Select(s => (s.SimulacaoId, s.JogoId, s.GolsMandante, s.GolsVisitante))
            .ToList();
    }

    /// <summary>Interceptor que faz o SaveChanges falhar depois que o serviço já alterou os jogos em memória.</summary>
    private sealed class FalhaAoGravar : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) =>
            throw new DbUpdateException("Falha simulada no SaveChanges.");
    }
}
