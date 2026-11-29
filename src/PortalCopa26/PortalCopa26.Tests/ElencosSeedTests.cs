using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using PortalCopa26.Data;
using PortalCopa26.Data.Seed;
using PortalCopa26.Models;

namespace PortalCopa26.Tests;

/// <summary>Carga dos elencos: jogadores oficiais e complementos de elencos incompletos.</summary>
public class ElencosSeedTests
{
    [Fact]
    public async Task JogadoresDoArquivoPrincipal_NaoSaoGeradosEMantemIdadeEGols()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var porChave = (await contexto.Jogadores
                .Select(j => new { j.Selecao!.CodigoFifa, j.Nome, j.Gerado, j.Idade, j.Gols })
                .ToListAsync())
            .ToDictionary(j => (j.CodigoFifa, j.Nome));

        var oficiais = LerSeed<JogadorPrincipalSeed>("jogadores.json");

        Assert.Equal(1238, oficiais.Count);
        Assert.All(oficiais, o =>
        {
            var j = porChave[(o.Selecao, o.Nome)];
            Assert.False(j.Gerado);
            Assert.Equal(o.Idade, j.Idade);
            Assert.Equal(o.Gols, j.Gols);
        });
    }

    [Fact]
    public async Task TodasAsSelecoes_TemNoMinimo26_BrasilCom27()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var porSelecao = await ContarPorSelecaoAsync(contexto);

        Assert.Equal(48, porSelecao.Count);
        Assert.Equal(27, porSelecao["BRA"]);
        Assert.All(porSelecao.Where(p => p.Key != "BRA"), p => Assert.Equal(26, p.Value));
        Assert.Equal(1249, await contexto.Jogadores.CountAsync());
        Assert.Equal(2, await contexto.Jogadores.CountAsync(j => j.Gerado));
    }

    [Fact]
    public async Task Escocia_CompletadaSoComConvocadosOficiais()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var escocia = await ElencoAsync(contexto, "SCO");
        var mcTominay = escocia.Single(j => j.Nome == "Scott McTominay");

        Assert.Equal(26, escocia.Count);
        Assert.DoesNotContain(escocia, j => j.Gerado);
        Assert.Equal(Posicao.MeioCampista, mcTominay.Posicao);
        Assert.Null(mcTominay.Idade);
        Assert.Null(mcTominay.Gols);
        Assert.Equal(0, mcTominay.ParticipacoesCopas);
        Assert.Contains(escocia, j => j.Nome == "John McGinn" && j.Posicao == Posicao.MeioCampista);
    }

    [Fact]
    public async Task Brasil_EdersonGoleiroEEdersonMeioCampistaSaoDistintos()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var brasil = await ElencoAsync(contexto, "BRA");

        Assert.Equal(27, brasil.Count);
        Assert.DoesNotContain(brasil, j => j.Gerado);
        Assert.Contains(brasil, j => j.Nome == "Ederson" && j.Posicao == Posicao.Goleiro);
        Assert.Contains(brasil, j => j.Nome == "Éderson" && j.Posicao == Posicao.MeioCampista);
        Assert.Contains(brasil, j => j.Nome == "Roger");
        Assert.Equal(3, brasil.Count(j => j.Posicao == Posicao.Goleiro));
    }

    [Fact]
    public async Task NovaZelandiaEEstadosUnidos_TemUmGeradoCada()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var nzl = await ElencoAsync(contexto, "NZL");
        var usa = await ElencoAsync(contexto, "USA");

        Assert.Equal((26, 1), (nzl.Count, nzl.Count(j => j.Gerado)));
        Assert.Equal(0, nzl.Single(j => j.Gerado).ParticipacoesCopas);
        Assert.Equal((26, 1), (usa.Count, usa.Count(j => j.Gerado)));
        Assert.False(usa.Single(j => j.Nome == "Mark McKenzie").Gerado);
    }

    [Fact]
    public async Task Argentina_SemComplementos_IncluiMessi()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var argentina = await ElencoAsync(contexto, "ARG");
        var messi = argentina.Single(j => j.Nome == "Lionel Messi");

        Assert.Equal(26, argentina.Count);
        Assert.DoesNotContain(argentina, j => j.Gerado);
        Assert.Equal((Posicao.Atacante, 38, 20), (messi.Posicao, messi.Idade, messi.Gols));
    }

    [Fact]
    public async Task SeedDeNovo_NaoInsereNemRemoveJogadores()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();
        var antes = await contexto.Jogadores.OrderBy(j => j.Id).Select(j => j.Id).ToListAsync();

        await ReexecutarSeedAsync(banco);

        Assert.Equal(antes, await contexto.Jogadores.OrderBy(j => j.Id).Select(j => j.Id).ToListAsync());
    }

    [Fact]
    public async Task BancoPopuladoSemComplementos_RecebeOs11SemAlterarExistentes()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var complementos = LerSeed<ComplementoSeed>("jogadores_complementares.json");

        await using (var contexto = banco.CriarContexto())
        {
            foreach (var c in complementos)
            {
                await contexto.Jogadores
                    .Where(j => j.Selecao!.CodigoFifa == c.Selecao && j.Nome == c.Nome)
                    .ExecuteDeleteAsync();
            }

            Assert.Equal(1238, await contexto.Jogadores.CountAsync());
        }

        var existentes = await InstantaneoAsync(banco);

        await ReexecutarSeedAsync(banco);

        await using (var contexto = banco.CriarContexto())
        {
            Assert.Equal(1249, await contexto.Jogadores.CountAsync());
        }

        var depois = await InstantaneoAsync(banco);
        Assert.All(existentes, e => Assert.Equal(e.Value, depois[e.Key]));
    }

    [Fact]
    public async Task SelecaoQuePassaA26Oficiais_PerdeOsGerados()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        await using (var contexto = banco.CriarContexto())
        {
            var nzlId = await contexto.Selecoes.Where(s => s.CodigoFifa == "NZL").Select(s => s.Id).SingleAsync();
            contexto.Jogadores.Add(new Jogador { Nome = "Oficial de Teste", Posicao = Posicao.Defensor, SelecaoId = nzlId });
            await contexto.SaveChangesAsync();
        }

        var oficiaisAntes = await InstantaneoAsync(banco, "NZL");

        await ReexecutarSeedAsync(banco);

        await using (var contexto = banco.CriarContexto())
        {
            var nzl = await ElencoAsync(contexto, "NZL");
            Assert.Equal(26, nzl.Count);
            Assert.DoesNotContain(nzl, j => j.Gerado);
        }

        Assert.Equal(oficiaisAntes.Where(o => !o.Value.Gerado), (await InstantaneoAsync(banco, "NZL")).AsEnumerable());
    }

    [Fact]
    public async Task SelecaoForaDoArquivoComGerados_PerdeOsGerados()
    {
        await using var banco = await BancoDeTeste.CriarAsync();

        await using (var contexto = banco.CriarContexto())
        {
            var argId = await contexto.Selecoes.Where(s => s.CodigoFifa == "ARG").Select(s => s.Id).SingleAsync();
            contexto.Jogadores.Add(new Jogador { Nome = "Gerado Antigo", Posicao = Posicao.Atacante, Gerado = true, SelecaoId = argId });
            await contexto.SaveChangesAsync();
        }

        await ReexecutarSeedAsync(banco);

        await using (var contexto = banco.CriarContexto())
        {
            var argentina = await ElencoAsync(contexto, "ARG");
            Assert.Equal(26, argentina.Count);
            Assert.DoesNotContain(argentina, j => j.Gerado);
        }
    }

    [Fact]
    public async Task NenhumaSelecao_TemNomeRepetido()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var repetidos = await contexto.Jogadores
            .GroupBy(j => new { j.SelecaoId, j.Nome })
            .Where(g => g.Count() > 1)
            .Select(g => g.Key.Nome)
            .ToListAsync();

        Assert.Empty(repetidos);
        Assert.Equal(Posicao.Atacante, (await ElencoAsync(contexto, "SCO")).Single(j => j.Nome == "Findlay Curtis").Posicao);
    }

    [Fact]
    public async Task Marquinhos_TemAsCopasInformadas()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        Assert.Equal(3, (await ElencoAsync(contexto, "BRA")).Single(j => j.Nome == "Marquinhos").ParticipacoesCopas);
    }

    internal static List<T> LerSeed<T>(string arquivo)
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", arquivo);
        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(caminho), new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new InvalidOperationException($"Arquivo de seed vazio: {arquivo}");
    }

    private static async Task ReexecutarSeedAsync(BancoDeTeste banco)
    {
        await using var contexto = banco.CriarContexto();
        await new DatabaseSeeder(NullLogger<DatabaseSeeder>.Instance).SeedAsync(contexto);
    }

    private static Task<List<Jogador>> ElencoAsync(PortalCopaDbContext contexto, string codigo) =>
        contexto.Jogadores.AsNoTracking().Where(j => j.Selecao!.CodigoFifa == codigo).ToListAsync();

    private static async Task<Dictionary<string, int>> ContarPorSelecaoAsync(PortalCopaDbContext contexto) =>
        await contexto.Jogadores
            .GroupBy(j => j.Selecao!.CodigoFifa)
            .Select(g => new { g.Key, Total = g.Count() })
            .ToDictionaryAsync(g => g.Key, g => g.Total);

    /// <summary>Id → dados do jogador, para comparar o banco antes e depois do seed.</summary>
    private static async Task<SortedDictionary<int, JogadorInstantaneo>> InstantaneoAsync(BancoDeTeste banco, string? codigo = null)
    {
        await using var contexto = banco.CriarContexto();
        var consulta = contexto.Jogadores.AsNoTracking();
        if (codigo is not null)
        {
            consulta = consulta.Where(j => j.Selecao!.CodigoFifa == codigo);
        }

        return new SortedDictionary<int, JogadorInstantaneo>(await consulta.ToDictionaryAsync(
            j => j.Id,
            j => new JogadorInstantaneo(j.Nome, j.Posicao, j.Idade, j.Gols, j.ParticipacoesCopas, j.Gerado)));
    }

    private sealed record JogadorInstantaneo(string Nome, Posicao Posicao, int? Idade, int? Gols, int Copas, bool Gerado);

    private sealed record JogadorPrincipalSeed(string Selecao, string Nome, int Idade, int Gols);

    private sealed record ComplementoSeed(string Selecao, string Nome);
}
