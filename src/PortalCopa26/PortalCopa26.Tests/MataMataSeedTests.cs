using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PortalCopa26.Data.Seed;
using PortalCopa26.Models;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>
/// Carga dos jogos do mata-mata e dos vínculos de origem (Oitavas, Quartas, Semifinais, 3º lugar e Final) a partir de
/// jogos.json, gerado de ./fontes/copa2026_Jogos_Segunda_fase.txt, copa2026_jogos_oitavas.txt, copa2026_jogos_quartas.txt,
/// copa2026_jogos_semifinal.txt, copa2026_jogo_terceiro_lugar.txt e copa2026_jogo_final.txt.
/// </summary>
public class MataMataSeedTests
{
    [Fact]
    public async Task BancoNovo_104JogosComIdIgualAoNumero()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var jogos = await db.Jogos.AsNoTracking().Select(j => new { j.Id, j.Numero }).ToListAsync();

        Assert.Equal(104, jogos.Count);
        Assert.All(jogos, j => Assert.Equal(j.Numero, j.Id));
    }

    [Fact]
    public async Task SegundaFase_16JogosComSelecoesESemPlacar()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var jogos = await db.Jogos.AsNoTracking().Where(j => j.Fase == Fase.SegundaFase).ToListAsync();

        Assert.Equal(16, jogos.Count);
        Assert.Equal(
            Enumerable.Range(1, 16).Select(n => $"Segundafase {n}").Order(),
            jogos.Select(j => j.Rotulo!).Order());
        Assert.All(jogos, j =>
        {
            Assert.NotNull(j.SelecaoMandanteId);
            Assert.NotNull(j.SelecaoVisitanteId);
            Assert.Null(j.GolsMandante);
            Assert.Null(j.GolsVisitante);
            Assert.Null(j.JogoOrigemMandanteId);
        });
    }

    [Fact]
    public async Task Segundafase9_BrasilXJapaoEmHouston()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var jogo = await db.Jogos.AsNoTracking()
            .Include(j => j.SelecaoMandante).Include(j => j.SelecaoVisitante).Include(j => j.Estadio)
            .SingleAsync(j => j.Rotulo == "Segundafase 9");

        Assert.Equal("BRA", jogo.SelecaoMandante!.CodigoFifa);
        Assert.Equal("JPN", jogo.SelecaoVisitante!.CodigoFifa);
        Assert.Equal(new DateTime(2026, 6, 29, 14, 0, 0), HorarioBrasilia.ParaBrasilia(jogo.DataHoraUtc));
        Assert.Equal("NRG Stadium", jogo.Estadio!.Nome);
        Assert.Equal("Houston", jogo.Estadio.Cidade);
    }

    [Fact]
    public async Task Oitavas_8JogosSemSelecaoVinculadosA16JogosDistintosDaSegundaFase()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var oitavas = await db.Jogos.AsNoTracking().Where(j => j.Fase == Fase.Oitavas).ToListAsync();
        var segunda = await db.Jogos.AsNoTracking()
            .Where(j => j.Fase == Fase.SegundaFase).ToDictionaryAsync(j => j.Id, j => j.Rotulo!);

        Assert.Equal(8, oitavas.Count);
        Assert.All(oitavas, j =>
        {
            Assert.Null(j.SelecaoMandanteId);
            Assert.Null(j.SelecaoVisitanteId);
            Assert.Null(j.GolsMandante);
            Assert.Equal(TipoVaga.Vencedor, j.TipoVagaMandante);
            Assert.Equal(TipoVaga.Vencedor, j.TipoVagaVisitante);
            // A descrição da vaga e o vínculo apontam para o mesmo jogo.
            Assert.Equal($"Venc. {segunda[j.JogoOrigemMandanteId!.Value]}", j.DescricaoMandante);
            Assert.Equal($"Venc. {segunda[j.JogoOrigemVisitanteId!.Value]}", j.DescricaoVisitante);
        });

        var origens = oitavas.SelectMany(j => new[] { j.JogoOrigemMandanteId!.Value, j.JogoOrigemVisitanteId!.Value }).ToList();
        Assert.Equal(16, origens.Distinct().Count());
        Assert.Equal(segunda.Keys.Order(), origens.Order());
    }

    [Fact]
    public async Task Oitavas6_AztecaComOrigensSegundafase11E12()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var jogo = await db.Jogos.AsNoTracking()
            .Include(j => j.Estadio).Include(j => j.JogoOrigemMandante).Include(j => j.JogoOrigemVisitante)
            .SingleAsync(j => j.Rotulo == "Oitavas 6");

        Assert.Equal(new DateTime(2026, 7, 5, 21, 0, 0), HorarioBrasilia.ParaBrasilia(jogo.DataHoraUtc));
        Assert.Equal("Estádio Azteca", jogo.Estadio!.Nome);
        Assert.Equal("Cidade do México", jogo.Estadio.Cidade);
        Assert.Equal("Segundafase 11", jogo.JogoOrigemMandante!.Rotulo);
        Assert.Equal("Segundafase 12", jogo.JogoOrigemVisitante!.Rotulo);
    }

    [Fact]
    public async Task TerceiroLugarEFinal_VinculadosAsSemifinais()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var finais = await db.Jogos.AsNoTracking()
            .Include(j => j.JogoOrigemMandante).Include(j => j.JogoOrigemVisitante)
            .Where(j => j.Fase == Fase.TerceiroLugar || j.Fase == Fase.Final)
            .ToListAsync();

        Assert.Equal(["Final", "Terceiro lugar"], finais.Select(j => j.Rotulo!).Order());

        var terceiro = finais.Single(j => j.Fase == Fase.TerceiroLugar);
        Assert.Equal(("Semifinal 1", "Semifinal 2"), (terceiro.JogoOrigemMandante!.Rotulo, terceiro.JogoOrigemVisitante!.Rotulo));
        Assert.Equal(((TipoVaga?)TipoVaga.Perdedor, (TipoVaga?)TipoVaga.Perdedor), (terceiro.TipoVagaMandante, terceiro.TipoVagaVisitante));
        Assert.Equal(("Perd. Semifinal 1", "Perd. Semifinal 2"), (terceiro.DescricaoMandante, terceiro.DescricaoVisitante));

        var final = finais.Single(j => j.Fase == Fase.Final);
        Assert.Equal(("Semifinal 1", "Semifinal 2"), (final.JogoOrigemMandante!.Rotulo, final.JogoOrigemVisitante!.Rotulo));
        Assert.Equal(("Venc. Semifinal 1", "Venc. Semifinal 2"), (final.DescricaoMandante, final.DescricaoVisitante));
        AssertVagasDeVencedorSemSelecao(final);

        Assert.All(finais, j => Assert.Null(j.SelecaoMandanteId ?? j.SelecaoVisitanteId));
    }

    [Fact]
    public async Task SegundoInicio_NaoInsereNemAlteraJogos()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var antes = await InstantaneoAsync(banco);

        await SemearAsync(banco);

        var depois = await InstantaneoAsync(banco);
        Assert.Equal(antes, depois);
        Assert.Equal(104, depois.Count);
        Assert.Equal(104, depois.Select(j => j.Numero).Distinct().Count());
        Assert.Single(depois, j => j.Fase == Fase.TerceiroLugar);
        Assert.Single(depois, j => j.Fase == Fase.Final);
    }

    [Fact]
    public async Task BancoAntigoSemVinculos_RecebeVinculosEPreservaResultadoESimulacao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var jogoGrupoId = await PrimeiroJogoDoGrupoAsync(banco);
        await banco.CriarGrupos().SalvarResultadoAsync(jogoGrupoId, 2, 1);
        await banco.CriarServico().SalvarPlacarAsync(jogoGrupoId, 3, 3);
        var vinculados = await InstantaneoAsync(banco);

        await using (var db = banco.CriarContexto())
        {
            await db.Jogos.ExecuteUpdateAsync(s => s
                .SetProperty(j => j.JogoOrigemMandanteId, (int?)null)
                .SetProperty(j => j.TipoVagaMandante, (TipoVaga?)null)
                .SetProperty(j => j.JogoOrigemVisitanteId, (int?)null)
                .SetProperty(j => j.TipoVagaVisitante, (TipoVaga?)null));
        }

        await SemearAsync(banco);

        Assert.Equal(vinculados, await InstantaneoAsync(banco));
        await using var verificacao = banco.CriarContexto();
        var jogoGrupo = await verificacao.Jogos.AsNoTracking().SingleAsync(j => j.Id == jogoGrupoId);
        Assert.Equal((2, 1), (jogoGrupo.GolsMandante, jogoGrupo.GolsVisitante));
        var simulado = await verificacao.SimulacaoJogos.AsNoTracking().SingleAsync(s => s.JogoId == jogoGrupoId);
        Assert.Equal((3, 3), (simulado.GolsMandante, simulado.GolsVisitante));
    }

    [Fact]
    public async Task JogoDaSegundaFaseAusente_EInseridoSemAlterarOsDemais()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        await using (var db = banco.CriarContexto())
        {
            var oitavas2 = await db.Jogos.SingleAsync(j => j.Rotulo == "Oitavas 2");
            oitavas2.JogoOrigemMandanteId = null;
            oitavas2.TipoVagaMandante = null;
            await db.SaveChangesAsync();
            await db.Jogos.Where(j => j.Rotulo == "Segundafase 3").ExecuteDeleteAsync();
        }

        var outrosAntes = (await InstantaneoAsync(banco)).Where(j => j.Rotulo != "Oitavas 2").ToList();

        await SemearAsync(banco);

        await using var verificacao = banco.CriarContexto();
        var sf3 = await verificacao.Jogos.AsNoTracking()
            .Include(j => j.SelecaoMandante).Include(j => j.SelecaoVisitante)
            .SingleAsync(j => j.Rotulo == "Segundafase 3");
        Assert.Equal(("RSA", "CAN"), (sf3.SelecaoMandante!.CodigoFifa, sf3.SelecaoVisitante!.CodigoFifa));
        var oitavas = await verificacao.Jogos.AsNoTracking().SingleAsync(j => j.Rotulo == "Oitavas 2");
        Assert.Equal(sf3.Id, oitavas.JogoOrigemMandanteId);
        var outrosDepois = (await InstantaneoAsync(banco))
            .Where(j => j.Rotulo != "Oitavas 2" && j.Rotulo != "Segundafase 3").ToList();
        Assert.Equal(outrosAntes, outrosDepois);
    }

    [Fact]
    public async Task BancoNovo_QuartasVinculadasAosVencedoresDasOitavas()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var quartas = await db.Jogos.AsNoTracking()
            .Include(j => j.JogoOrigemMandante).Include(j => j.JogoOrigemVisitante)
            .Where(j => j.Fase == Fase.Quartas)
            .ToListAsync();

        Assert.Equal(4, quartas.Count);
        for (var n = 1; n <= 4; n++)
        {
            var jogo = quartas.Single(j => j.Rotulo == $"Quartas {n}");
            Assert.Equal($"Oitavas {2 * n - 1}", jogo.JogoOrigemMandante!.Rotulo);
            Assert.Equal($"Oitavas {2 * n}", jogo.JogoOrigemVisitante!.Rotulo);
            AssertVagasDeVencedorSemSelecao(jogo);
        }

        // Cada jogo das Oitavas alimenta exatamente uma vaga das Quartas.
        var origens = quartas.SelectMany(j => new[] { j.JogoOrigemMandante!.Rotulo, j.JogoOrigemVisitante!.Rotulo });
        Assert.Equal(Enumerable.Range(1, 8).Select(n => $"Oitavas {n}").Order(), origens.Order());
    }

    [Fact]
    public async Task BancoNovo_SemifinaisVinculadasAosVencedoresDasQuartas()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var semifinais = await db.Jogos.AsNoTracking()
            .Include(j => j.JogoOrigemMandante).Include(j => j.JogoOrigemVisitante)
            .Where(j => j.Fase == Fase.Semifinal)
            .ToListAsync();

        Assert.Equal(2, semifinais.Count);
        var semifinal1 = semifinais.Single(j => j.Rotulo == "Semifinal 1");
        var semifinal2 = semifinais.Single(j => j.Rotulo == "Semifinal 2");
        Assert.Equal(("Quartas 1", "Quartas 2"), (semifinal1.JogoOrigemMandante!.Rotulo, semifinal1.JogoOrigemVisitante!.Rotulo));
        Assert.Equal(("Quartas 3", "Quartas 4"), (semifinal2.JogoOrigemMandante!.Rotulo, semifinal2.JogoOrigemVisitante!.Rotulo));
        Assert.All(semifinais, AssertVagasDeVencedorSemSelecao);
    }

    [Fact]
    public async Task BancoComOitavasESemifinaisJogadas_RecebeVinculosDasFasesFinaisSemAlterarResultados()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var jogoGrupoId = await PrimeiroJogoDoGrupoAsync(banco);
        await banco.CriarServico().SalvarPlacarAsync(jogoGrupoId, 3, 3);
        await using (var db = banco.CriarContexto())
        {
            await db.Jogos.Where(j => j.Rotulo == "Oitavas 1")
                .ExecuteUpdateAsync(s => s.SetProperty(j => j.GolsMandante, 2).SetProperty(j => j.GolsVisitante, 1));
            await db.Jogos.Where(j => j.Rotulo == "Semifinal 1")
                .ExecuteUpdateAsync(s => s.SetProperty(j => j.GolsMandante, 1).SetProperty(j => j.GolsVisitante, 1)
                    .SetProperty(j => j.PenaltisMandante, 4).SetProperty(j => j.PenaltisVisitante, 5));
            await db.Jogos.Where(j => j.Fase == Fase.Quartas || j.Fase == Fase.Semifinal
                    || j.Fase == Fase.TerceiroLugar || j.Fase == Fase.Final)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(j => j.JogoOrigemMandanteId, (int?)null)
                    .SetProperty(j => j.TipoVagaMandante, (TipoVaga?)null)
                    .SetProperty(j => j.JogoOrigemVisitanteId, (int?)null)
                    .SetProperty(j => j.TipoVagaVisitante, (TipoVaga?)null));
        }

        var antes = await InstantaneoAsync(banco);

        await SemearAsync(banco);

        var depois = await InstantaneoAsync(banco);
        var faseFinal = new[] { Fase.Quartas, Fase.Semifinal, Fase.TerceiroLugar, Fase.Final };
        Assert.Equal(antes.Where(j => !faseFinal.Contains(j.Fase)), depois.Where(j => !faseFinal.Contains(j.Fase)));
        Assert.All(depois.Where(j => faseFinal.Contains(j.Fase)), j =>
        {
            Assert.NotNull(j.OrigemMandante);
            Assert.NotNull(j.OrigemVisitante);
            Assert.Equal(antes.Single(a => a.Numero == j.Numero) with
            {
                OrigemMandante = j.OrigemMandante, TipoMandante = j.TipoMandante,
                OrigemVisitante = j.OrigemVisitante, TipoVisitante = j.TipoVisitante
            }, j);
        });
        Assert.Equal((2, 1), depois.Where(j => j.Rotulo == "Oitavas 1").Select(j => (j.GolsMandante, j.GolsVisitante)).Single());
        Assert.Equal((1, 1), depois.Where(j => j.Rotulo == "Semifinal 1").Select(j => (j.GolsMandante, j.GolsVisitante)).Single());
        Assert.Equal(104, depois.Count);

        await using var verificacao = banco.CriarContexto();
        var simulado = await verificacao.SimulacaoJogos.AsNoTracking().SingleAsync(s => s.JogoId == jogoGrupoId);
        Assert.Equal((3, 3), (simulado.GolsMandante, simulado.GolsVisitante));
    }

    [Fact]
    public async Task SegundoInicio_RegistraSeedJaAplicado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var logger = new LoggerDeTeste();

        await using (var db = banco.CriarContexto())
        {
            await new DatabaseSeeder(logger).SeedAsync(db);
        }

        Assert.Contains(logger.Mensagens, m => m.StartsWith("Seed já aplicado"));
        foreach (var fase in new[] { "Oitavas", "Quartas", "Semifinais", "Terceiro lugar", "Final" })
        {
            Assert.Contains($"Seed vínculos ({fase}): já gravados, nada alterado.", logger.Mensagens);
        }
    }

    [Theory]
    [InlineData("Oitavas 1", "Segundafase 99")]
    [InlineData("Quartas 1", "Oitavas 99")]
    [InlineData("Semifinal 1", "Quartas 9")]
    [InlineData("Terceiro lugar", "Semifinal 9")]
    [InlineData("Final", "Semifinal 9")]
    public async Task RotuloDeOrigemInexistente_InterrompeACargaCitandoORotulo(string jogoAlterado, string origemInexistente)
    {
        var pasta = Path.Combine(Path.GetTempPath(), $"portalcopa-seed-{Guid.NewGuid():N}");
        Directory.CreateDirectory(pasta);
        try
        {
            var origem = Path.Combine(AppContext.BaseDirectory, "Data", "Seed");
            foreach (var arquivo in Directory.GetFiles(origem, "*.json"))
            {
                File.Copy(arquivo, Path.Combine(pasta, Path.GetFileName(arquivo)));
            }

            var caminhoJogos = Path.Combine(pasta, "jogos.json");
            var jogos = JsonNode.Parse(await File.ReadAllTextAsync(caminhoJogos))!.AsArray();
            var alterado = jogos.Single(j => (string?)j!["rotulo"] == jogoAlterado)!;
            alterado["origemMandante"]!["rotulo"] = origemInexistente;
            await File.WriteAllTextAsync(caminhoJogos, jogos.ToJsonString());

            await using var banco = await BancoDeTeste.CriarVazioAsync();
            await using var db = banco.CriarContexto();
            var seeder = new DatabaseSeeder(NullLogger<DatabaseSeeder>.Instance, pasta);

            var erro = await Assert.ThrowsAsync<InvalidOperationException>(() => seeder.SeedAsync(db));
            Assert.Contains(origemInexistente, erro.Message);
        }
        finally
        {
            Directory.Delete(pasta, recursive: true);
        }
    }

    private static async Task SemearAsync(BancoDeTeste banco)
    {
        await using var db = banco.CriarContexto();
        await new DatabaseSeeder(NullLogger<DatabaseSeeder>.Instance).SeedAsync(db);
    }

    private static async Task<int> PrimeiroJogoDoGrupoAsync(BancoDeTeste banco)
    {
        await using var db = banco.CriarContexto();
        return await db.Jogos.Where(j => j.Fase == Fase.Grupos).OrderBy(j => j.Numero).Select(j => j.Id).FirstAsync();
    }

    /// <summary>Estado comparável dos jogos (sem Id, que muda quando um jogo é reinserido).</summary>
    private static async Task<List<JogoInstantaneo>> InstantaneoAsync(BancoDeTeste banco)
    {
        await using var db = banco.CriarContexto();
        return await db.Jogos.AsNoTracking()
            .OrderBy(j => j.Numero)
            .Select(j => new JogoInstantaneo(
                j.Numero, j.Rotulo, j.Fase, j.DataHoraUtc, j.EstadioId, j.SelecaoMandanteId, j.SelecaoVisitanteId,
                j.JogoOrigemMandante != null ? j.JogoOrigemMandante.Rotulo : null, j.TipoVagaMandante,
                j.JogoOrigemVisitante != null ? j.JogoOrigemVisitante.Rotulo : null, j.TipoVagaVisitante,
                j.GolsMandante, j.GolsVisitante))
            .ToListAsync();
    }

    /// <summary>Vagas das Quartas, das Semifinais e da Final: só vínculos de vencedor, sem seleção e sem placar.</summary>
    private static void AssertVagasDeVencedorSemSelecao(Jogo jogo)
    {
        Assert.Equal((TipoVaga?)TipoVaga.Vencedor, jogo.TipoVagaMandante);
        Assert.Equal((TipoVaga?)TipoVaga.Vencedor, jogo.TipoVagaVisitante);
        Assert.Null(jogo.SelecaoMandanteId);
        Assert.Null(jogo.SelecaoVisitanteId);
        Assert.Null(jogo.GolsMandante);
        Assert.Null(jogo.GolsVisitante);
    }

    /// <summary>Guarda as mensagens já formatadas, para verificar o log da carga.</summary>
    private sealed class LoggerDeTeste : ILogger<DatabaseSeeder>
    {
        public List<string> Mensagens { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Mensagens.Add(formatter(state, exception));
    }

    private sealed record JogoInstantaneo(
        int Numero, string? Rotulo, Fase Fase, DateTime DataHoraUtc, int EstadioId, int? MandanteId, int? VisitanteId,
        string? OrigemMandante, TipoVaga? TipoMandante, string? OrigemVisitante, TipoVaga? TipoVisitante,
        int? GolsMandante, int? GolsVisitante);
}
