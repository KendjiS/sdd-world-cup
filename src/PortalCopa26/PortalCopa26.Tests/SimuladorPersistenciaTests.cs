using Microsoft.EntityFrameworkCore;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>Persistência da simulação atual no SQLite, usando o banco real do seed.</summary>
public class SimuladorPersistenciaTests
{
    private static readonly DateTimeOffset Inicio = new(2026, 6, 11, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task SalvarPlacarCompleto_CriaSimulacaoAtualEGravaOResultado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogo = await JogoDoGrupoAsync(servico, "C");

        await servico.SalvarPlacarAsync(jogo.Id, 2, 1);

        var simulacoes = await SimulacoesAsync(banco);
        var linhas = await LinhasAsync(banco);
        var simulacao = Assert.Single(simulacoes);
        Assert.Equal(SimuladorService.NomeSimulacaoAtual, simulacao.Nome);
        var linha = Assert.Single(linhas);
        Assert.Equal((jogo.Id, 2, 1), (linha.JogoId, linha.GolsMandante, linha.GolsVisitante));
        Assert.Equal(simulacao.Id, linha.SimulacaoId);
    }

    [Fact]
    public async Task PlacarIncompleto_SemSimulacaoExistente_NaoCriaSimulacao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogo = await JogoDoGrupoAsync(servico, "C");

        await servico.SalvarPlacarAsync(jogo.Id, 2, null);

        Assert.Empty(await SimulacoesAsync(banco));
        Assert.Empty(await LinhasAsync(banco));
    }

    [Fact]
    public async Task NovoPlacarDoMesmoJogo_AtualizaALinhaSemDuplicar()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var relogio = new RelogioFixo(Inicio);
        var servico = banco.CriarServico(relogio: relogio);
        var jogo = await JogoDoGrupoAsync(servico, "C");

        await servico.SalvarPlacarAsync(jogo.Id, 2, 1);
        relogio.Avancar(TimeSpan.FromHours(1));
        await servico.SalvarPlacarAsync(jogo.Id, 0, 3);

        var linha = Assert.Single(await LinhasAsync(banco));
        Assert.Equal((0, 3), (linha.GolsMandante, linha.GolsVisitante));
        var simulacao = Assert.Single(await SimulacoesAsync(banco));
        Assert.Equal(Inicio.UtcDateTime.AddHours(1), simulacao.AtualizadaEmUtc);
        Assert.Equal(Inicio.UtcDateTime, simulacao.CriadaEmUtc);
    }

    [Fact]
    public async Task LadoApagado_RemoveOResultadoGravadoMasMantemASimulacao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogo = await JogoDoGrupoAsync(servico, "C");
        await servico.SalvarPlacarAsync(jogo.Id, 2, 1);

        await servico.SalvarPlacarAsync(jogo.Id, null, 1);

        Assert.Empty(await LinhasAsync(banco));
        Assert.Single(await SimulacoesAsync(banco));
    }

    [Fact]
    public async Task ApagarPlacarQueNaoExiste_NaoAlteraNada()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogoA = await JogoDoGrupoAsync(servico, "C", 0);
        var jogoB = await JogoDoGrupoAsync(servico, "C", 1);
        await servico.SalvarPlacarAsync(jogoA.Id, 1, 1);

        await servico.SalvarPlacarAsync(jogoB.Id, null, null);

        var linha = Assert.Single(await LinhasAsync(banco));
        Assert.Equal(jogoA.Id, linha.JogoId);
    }

    [Theory]
    [InlineData(31, 0)]
    [InlineData(0, 31)]
    [InlineData(-1, 0)]
    public async Task GolsForaDoIntervalo_LancaErroESemGravar(int golsMandante, int golsVisitante)
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogo = await JogoDoGrupoAsync(servico, "C");

        await Assert.ThrowsAsync<ArgumentException>(() => servico.SalvarPlacarAsync(jogo.Id, golsMandante, golsVisitante));

        Assert.Empty(await LinhasAsync(banco));
    }

    [Fact]
    public async Task GolsForaDoIntervalo_NaoApagaPlacarJaGravado()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogo = await JogoDoGrupoAsync(servico, "C");
        await servico.SalvarPlacarAsync(jogo.Id, 2, 1);

        await Assert.ThrowsAsync<ArgumentException>(() => servico.SalvarPlacarAsync(jogo.Id, 31, 1));

        var linha = Assert.Single(await LinhasAsync(banco));
        Assert.Equal((2, 1), (linha.GolsMandante, linha.GolsVisitante));
    }

    [Fact]
    public async Task JogoDeOutraFase_LancaErroESemGravar()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        int jogoMataMataId;
        await using (var contexto = banco.CriarContexto())
        {
            jogoMataMataId = await contexto.Jogos.Where(j => j.Fase != Fase.Grupos).Select(j => j.Id).FirstAsync();
        }
        var servico = banco.CriarServico();

        await Assert.ThrowsAsync<ArgumentException>(() => servico.SalvarPlacarAsync(jogoMataMataId, 1, 0));

        Assert.Empty(await LinhasAsync(banco));
    }

    [Fact]
    public async Task SalvarPlacar_NaoAlteraOsResultadosOficiais()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogo = await JogoDoGrupoAsync(servico, "C");
        var oficiaisAntes = await ResultadosOficiaisAsync(banco);

        await servico.SalvarPlacarAsync(jogo.Id, 4, 4);
        await servico.LimparTudoAsync();

        Assert.Equal(oficiaisAntes, await ResultadosOficiaisAsync(banco));
    }

    [Fact]
    public async Task ObterDados_SemSimulacao_NaoCriaLinhaNemSimulacao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();

        var dados = await servico.ObterDadosAsync();

        Assert.Empty(dados.Placares);
        Assert.Equal(72, dados.Jogos.Count);
        Assert.Empty(await SimulacoesAsync(banco));
    }

    [Fact]
    public async Task PlacaresRestauradosAposReinicio()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var jogo = await JogoDoGrupoAsync(banco.CriarServico(), "C");
        await banco.CriarServico().SalvarPlacarAsync(jogo.Id, 2, 1);

        // Nova instância, novo lock e novas conexões: simula reiniciar a aplicação.
        var dados = await banco.CriarServico(new SimulacaoGravacaoLock()).ObterDadosAsync();

        Assert.Equal(new PlacarSimuladoDto(2, 1), dados.Placares[jogo.Id]);
    }

    [Fact]
    public async Task LimparGrupo_RemoveSomenteOsJogosDoGrupo()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogoC = await JogoDoGrupoAsync(servico, "C");
        var jogoA = await JogoDoGrupoAsync(servico, "A");
        await servico.SalvarPlacarAsync(jogoC.Id, 1, 0);
        await servico.SalvarPlacarAsync(jogoA.Id, 3, 3);

        await servico.LimparGrupoAsync("c");

        var dados = await banco.CriarServico().ObterDadosAsync();
        Assert.DoesNotContain(jogoC.Id, dados.Placares.Keys);
        Assert.Equal(new PlacarSimuladoDto(3, 3), dados.Placares[jogoA.Id]);
    }

    [Fact]
    public async Task LimparTudo_RemoveTodosOsPlacares()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var jogoC = await JogoDoGrupoAsync(servico, "C");
        var jogoH = await JogoDoGrupoAsync(servico, "H");
        await servico.SalvarPlacarAsync(jogoC.Id, 1, 0);
        await servico.SalvarPlacarAsync(jogoH.Id, 0, 2);

        await servico.LimparTudoAsync();

        Assert.Empty(await LinhasAsync(banco));
        Assert.Empty((await banco.CriarServico().ObterDadosAsync()).Placares);
    }

    [Fact]
    public async Task LimparSemSimulacao_NaoFalhaENaoCriaSimulacao()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();

        await servico.LimparGrupoAsync("C");
        await servico.LimparTudoAsync();

        Assert.Empty(await SimulacoesAsync(banco));
    }

    [Fact]
    public async Task DuasAbas_UltimaGravacaoVence()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var gravacaoLock = new SimulacaoGravacaoLock();
        var abaA = banco.CriarServico(gravacaoLock);
        var abaB = banco.CriarServico(gravacaoLock);
        var jogo = await JogoDoGrupoAsync(abaA, "C");

        await abaA.SalvarPlacarAsync(jogo.Id, 2, 1);
        await abaB.SalvarPlacarAsync(jogo.Id, 0, 0);

        var linha = Assert.Single(await LinhasAsync(banco));
        Assert.Equal((0, 0), (linha.GolsMandante, linha.GolsVisitante));
        Assert.Equal(new PlacarSimuladoDto(0, 0), (await abaA.ObterDadosAsync()).Placares[jogo.Id]);
    }

    [Fact]
    public async Task GravacoesSimultaneasDoMesmoJogo_NaoViolamOIndiceUnico()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var gravacaoLock = new SimulacaoGravacaoLock();
        var servicos = Enumerable.Range(0, 20).Select(_ => banco.CriarServico(gravacaoLock)).ToList();
        var jogo = await JogoDoGrupoAsync(servicos[0], "C");

        await Task.WhenAll(servicos.Select((s, i) => s.SalvarPlacarAsync(jogo.Id, i % 10, i % 7)));

        var linha = Assert.Single(await LinhasAsync(banco));
        Assert.Equal(jogo.Id, linha.JogoId);
    }

    [Fact]
    public async Task GravacoesSimultaneasDeJogosDiferentes_PersistemTodas()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        var servico = banco.CriarServico();
        var dados = await servico.ObterDadosAsync();

        await Task.WhenAll(dados.Jogos.Select(j => servico.SalvarPlacarAsync(j.Id, 1, 0)));

        var restauradas = (await banco.CriarServico().ObterDadosAsync()).Placares;
        Assert.Equal(72, restauradas.Count);
        Assert.All(restauradas.Values, p => Assert.Equal(new PlacarSimuladoDto(1, 0), p));
    }

    private static async Task<JogoSimuladorDto> JogoDoGrupoAsync(ISimuladorService servico, string grupo, int indice = 0)
    {
        var dados = await servico.ObterDadosAsync();
        return dados.Jogos.Where(j => j.Grupo == grupo).ElementAt(indice);
    }

    private static async Task<List<Simulacao>> SimulacoesAsync(BancoDeTeste banco)
    {
        await using var contexto = banco.CriarContexto();
        return await contexto.Simulacoes.AsNoTracking().ToListAsync();
    }

    private static async Task<List<SimulacaoJogo>> LinhasAsync(BancoDeTeste banco)
    {
        await using var contexto = banco.CriarContexto();
        return await contexto.SimulacaoJogos.AsNoTracking().ToListAsync();
    }

    private static async Task<List<(int Id, int? Mandante, int? Visitante)>> ResultadosOficiaisAsync(BancoDeTeste banco)
    {
        await using var contexto = banco.CriarContexto();
        return await contexto.Jogos
            .AsNoTracking()
            .OrderBy(j => j.Id)
            .Select(j => new ValueTuple<int, int?, int?>(j.Id, j.GolsMandante, j.GolsVisitante))
            .ToListAsync();
    }
}
