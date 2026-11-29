using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

public sealed class SimuladorService(
    IDbContextFactory<PortalCopaDbContext> dbFactory,
    SimulacaoGravacaoLock gravacaoLock,
    TimeProvider timeProvider) : ISimuladorService
{
    /// <summary>Nome fixo da simulação atual; o visitante não informa nome.</summary>
    public const string NomeSimulacaoAtual = "Simulação atual";

    public const int GolsMinimo = 0;
    public const int GolsMaximo = 30;

    public async Task<DadosSimuladorDto> ObterDadosAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var ranking = await db.RankingFifa
            .AsNoTracking()
            .Where(r => r.SelecaoId != null)
            .Select(r => new { SelecaoId = r.SelecaoId!.Value, r.Posicao })
            .ToListAsync(cancellationToken);
        var posicoes = ranking
            .GroupBy(r => r.SelecaoId)
            .ToDictionary(g => g.Key, g => g.Min(r => r.Posicao));

        var selecoes = await db.Selecoes
            .AsNoTracking()
            .Select(s => new { s.Id, s.Nome, s.CodigoFifa, s.CabecaDeChave, Grupo = s.Grupo!.Codigo })
            .ToListAsync(cancellationToken);

        var porId = selecoes.ToDictionary(
            s => s.Id,
            s => new SelecaoSimuladorDto(s.Id, s.Nome, s.CodigoFifa, posicoes.TryGetValue(s.Id, out var p) ? p : null));

        // Ordem do seed (fonte oficial), com o cabeça de chave primeiro, como em GrupoService.
        var grupos = selecoes
            .GroupBy(s => s.Grupo)
            .OrderBy(g => g.Key)
            .Select(g => new GrupoSimuladorDto(
                g.Key,
                g.OrderByDescending(s => s.CabecaDeChave).ThenBy(s => s.Id).Select(s => porId[s.Id]).ToList()))
            .ToList();

        var jogos = await db.Jogos
            .AsNoTracking()
            .Where(j => j.Fase == Fase.Grupos && j.SelecaoMandanteId != null && j.SelecaoVisitanteId != null)
            .OrderBy(j => j.DataHoraUtc)
            .ThenBy(j => j.Numero)
            .Select(j => new
            {
                j.Id,
                j.Numero,
                j.DataHoraUtc,
                Grupo = j.Grupo!.Codigo,
                MandanteId = j.SelecaoMandanteId!.Value,
                VisitanteId = j.SelecaoVisitanteId!.Value,
            })
            .ToListAsync(cancellationToken);

        var placares = await db.SimulacaoJogos
            .AsNoTracking()
            .Where(sj => sj.Simulacao!.Nome == NomeSimulacaoAtual)
            .Select(sj => new { sj.JogoId, sj.GolsMandante, sj.GolsVisitante })
            .ToListAsync(cancellationToken);

        return new DadosSimuladorDto(
            grupos,
            jogos.Select(j => new JogoSimuladorDto(j.Id, j.Numero, j.DataHoraUtc, j.Grupo, porId[j.MandanteId], porId[j.VisitanteId])).ToList(),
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

    private static void ValidarGols(int? gols, string parametro)
    {
        if (gols is < GolsMinimo or > GolsMaximo)
        {
            throw new ArgumentException($"Os gols devem estar entre {GolsMinimo} e {GolsMaximo}.", parametro);
        }
    }
}
