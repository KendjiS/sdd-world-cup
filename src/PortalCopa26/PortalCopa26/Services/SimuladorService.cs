using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;
using PortalCopa26.Services.Classificacao;

namespace PortalCopa26.Services;

public sealed class SimuladorService(
    IDbContextFactory<PortalCopaDbContext> dbFactory,
    SimulacaoGravacaoLock gravacaoLock,
    TimeProvider timeProvider) : ISimuladorService
{
    /// <summary>Nome fixo da simulação atual; o visitante não informa nome.</summary>
    public const string NomeSimulacaoAtual = "Simulação atual";

    /// <summary>Leitura da estrutura da fase de grupos, compartilhada com a página de grupos.</summary>
    private readonly FaseGruposConsulta fases = new(dbFactory);

    public async Task<DadosSimuladorDto> ObterDadosAsync(CancellationToken cancellationToken = default)
    {
        var fase = await fases.ObterAsync(cancellationToken);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var placares = await db.SimulacaoJogos
            .AsNoTracking()
            .Where(sj => sj.Simulacao!.Nome == NomeSimulacaoAtual)
            .Select(sj => new { sj.JogoId, sj.GolsMandante, sj.GolsVisitante })
            .ToListAsync(cancellationToken);

        return new DadosSimuladorDto(
            fase.Grupos
                .Select(g => new GrupoSimuladorDto(g.Codigo, g.Selecoes.Select(ParaSimulador).ToList()))
                .ToList(),
            fase.Jogos
                .Select(j => new JogoSimuladorDto(j.Id, j.Numero, j.DataHoraUtc, j.Grupo, ParaSimulador(j.Mandante), ParaSimulador(j.Visitante)))
                .ToList(),
            placares.ToDictionary(p => p.JogoId, p => new PlacarSimuladoDto(p.GolsMandante, p.GolsVisitante)));
    }

    public async Task SalvarPlacarAsync(int jogoId, int? golsMandante, int? golsVisitante, CancellationToken cancellationToken = default)
    {
        ValidarGols(golsMandante, nameof(golsMandante));
        ValidarGols(golsVisitante, nameof(golsVisitante));

        using var _ = await gravacaoLock.AdquirirAsync(cancellationToken);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var ehFaseDeGrupos = await db.Jogos.AnyAsync(j => j.Id == jogoId && j.Fase == Fase.Grupos, cancellationToken);
        if (!ehFaseDeGrupos)
        {
            throw new ArgumentException($"O jogo {jogoId} não é um jogo da fase de grupos.", nameof(jogoId));
        }

        var completo = golsMandante.HasValue && golsVisitante.HasValue;
        var simulacao = await db.Simulacoes.FirstOrDefaultAsync(s => s.Nome == NomeSimulacaoAtual, cancellationToken);

        if (simulacao is null)
        {
            if (!completo)
            {
                return; // Nada a remover: a simulação atual ainda não existe.
            }

            var agora = timeProvider.GetUtcNow().UtcDateTime;
            simulacao = new Simulacao { Nome = NomeSimulacaoAtual, CriadaEmUtc = agora, AtualizadaEmUtc = agora };
            db.Simulacoes.Add(simulacao);
        }

        var existente = simulacao.Id == 0
            ? null
            : await db.SimulacaoJogos.FirstOrDefaultAsync(sj => sj.SimulacaoId == simulacao.Id && sj.JogoId == jogoId, cancellationToken);

        if (completo)
        {
            if (existente is null)
            {
                simulacao.Jogos.Add(new SimulacaoJogo { JogoId = jogoId, GolsMandante = golsMandante!.Value, GolsVisitante = golsVisitante!.Value });
            }
            else
            {
                existente.GolsMandante = golsMandante!.Value;
                existente.GolsVisitante = golsVisitante!.Value;
            }
        }
        else if (existente is not null)
        {
            db.SimulacaoJogos.Remove(existente);
        }
        else
        {
            return; // Placar incompleto sem resultado gravado: nada muda.
        }

        simulacao.AtualizadaEmUtc = timeProvider.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task LimparGrupoAsync(string codigoGrupo, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigoGrupo);
        var codigo = codigoGrupo.Trim().ToUpperInvariant();

        await RemoverAsync(
            q => q.Where(sj => sj.Jogo!.Fase == Fase.Grupos && sj.Jogo.Grupo!.Codigo == codigo),
            cancellationToken);
    }

    public Task LimparTudoAsync(CancellationToken cancellationToken = default) =>
        RemoverAsync(q => q, cancellationToken);

    private async Task RemoverAsync(Func<IQueryable<SimulacaoJogo>, IQueryable<SimulacaoJogo>> filtro, CancellationToken cancellationToken)
    {
        using var _ = await gravacaoLock.AdquirirAsync(cancellationToken);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var simulacao = await db.Simulacoes.FirstOrDefaultAsync(s => s.Nome == NomeSimulacaoAtual, cancellationToken);
        if (simulacao is null)
        {
            return;
        }

        var removidos = await filtro(db.SimulacaoJogos.Where(sj => sj.SimulacaoId == simulacao.Id))
            .ExecuteDeleteAsync(cancellationToken);

        if (removidos > 0)
        {
            simulacao.AtualizadaEmUtc = timeProvider.GetUtcNow().UtcDateTime;
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static SelecaoSimuladorDto ParaSimulador(SelecaoClassificavel s) =>
        new(s.Id, s.Nome, s.CodigoFifa, s.PosicaoRanking);

    private static void ValidarGols(int? gols, string parametro)
    {
        if (gols is < PlacarRegras.GolsMinimo or > PlacarRegras.GolsMaximo)
        {
            throw new ArgumentException($"Os gols devem estar entre {PlacarRegras.GolsMinimo} e {PlacarRegras.GolsMaximo}.", parametro);
        }
    }
}
