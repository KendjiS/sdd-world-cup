using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using PortalCopa26.Data.Seed;
using PortalCopa26.Models;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>
/// Carga dos jogos da Segunda Fase e das Oitavas (SeedJogosSegundaFase / SeedJogosOitavas) a partir de
/// jogos.json, gerado de ./fontes/copa2026_Jogos_Segunda_fase.txt e ./fontes/copa2026_jogos_oitavas.txt.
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
    public async Task QuartasEFasesSeguintes_SemVinculo()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var db = banco.CriarContexto();

        var finais = await db.Jogos.AsNoTracking()
            .Where(j => j.Fase != Fase.Grupos && j.Fase != Fase.SegundaFase && j.Fase != Fase.Oitavas)
            .ToListAsync();

        Assert.Equal(8, finais.Count);
        Assert.All(finais, j => Assert.Null(j.JogoOrigemMandanteId ?? j.JogoOrigemVisitanteId));
    }

    [Fact]
    public async Task SegundoInicio_NaoInsereNemAlteraJogos()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var antes = await InstantaneoAsync(banco);

        await SemearAsync(banco);

        Assert.Equal(antes, await InstantaneoAsync(banco));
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
    public async Task RotuloDeOrigemInexistente_InterrompeACargaCitandoORotulo()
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
            var oitavas1 = jogos.Single(j => (string?)j!["rotulo"] == "Oitavas 1")!;
            oitavas1["origemMandante"]!["rotulo"] = "Segundafase 99";
            await File.WriteAllTextAsync(caminhoJogos, jogos.ToJsonString());

            await using var banco = await BancoDeTeste.CriarVazioAsync();
            await using var db = banco.CriarContexto();
            var seeder = new DatabaseSeeder(NullLogger<DatabaseSeeder>.Instance, pasta);

            var erro = await Assert.ThrowsAsync<InvalidOperationException>(() => seeder.SeedAsync(db));
            Assert.Contains("Segundafase 99", erro.Message);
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

    private sealed record JogoInstantaneo(
        int Numero, string? Rotulo, Fase Fase, DateTime DataHoraUtc, int EstadioId, int? MandanteId, int? VisitanteId,
        string? OrigemMandante, TipoVaga? TipoMandante, string? OrigemVisitante, TipoVaga? TipoVisitante,
        int? GolsMandante, int? GolsVisitante);
}
