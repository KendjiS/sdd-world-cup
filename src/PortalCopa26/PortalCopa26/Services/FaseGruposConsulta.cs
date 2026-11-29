using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;
using PortalCopa26.Services.Classificacao;

namespace PortalCopa26.Services;

/// <summary>Grupo da fase de grupos com as suas seleções (cabeça de chave primeiro).</summary>
public sealed record GrupoFase(string Codigo, IReadOnlyList<SelecaoClassificavel> Selecoes);

/// <summary>
/// Jogo oficial da fase de grupos com as seleções definidas. <see cref="GolsMandante"/> e
/// <see cref="GolsVisitante"/> são os resultados oficiais gravados em Jogos (nulos quando não há).
/// </summary>
public sealed record JogoFase(
    int Id,
    int Numero,
    DateTime DataHoraUtc,
    string Grupo,
    SelecaoClassificavel Mandante,
    SelecaoClassificavel Visitante,
    int? GolsMandante,
    int? GolsVisitante,
    string Estadio,
    string Cidade);

/// <summary>Estrutura da fase de grupos: grupos com seleções e posição FIFA, e os jogos com resultados oficiais.</summary>
public sealed record DadosFaseGrupos(IReadOnlyList<GrupoFase> Grupos, IReadOnlyList<JogoFase> Jogos);

/// <summary>
/// Leitura compartilhada da estrutura da fase de grupos: grupos, seleções com posição no ranking
/// FIFA e os 72 jogos da fase de grupos com seus resultados oficiais. Não lê simulações.
/// </summary>
public sealed class FaseGruposConsulta(IDbContextFactory<PortalCopaDbContext> dbFactory)
{
    public async Task<DadosFaseGrupos> ObterAsync(CancellationToken cancellationToken = default)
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
            s => new SelecaoClassificavel(s.Id, s.Nome, s.CodigoFifa, posicoes.TryGetValue(s.Id, out var p) ? p : null));

        // Ordem do seed (fonte oficial), com o cabeça de chave primeiro, como em GrupoService.
        var grupos = selecoes
            .GroupBy(s => s.Grupo)
            .OrderBy(g => g.Key)
            .Select(g => new GrupoFase(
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
                j.GolsMandante,
                j.GolsVisitante,
                Estadio = j.Estadio!.Nome,
                j.Estadio.Cidade,
            })
            .ToListAsync(cancellationToken);

        return new DadosFaseGrupos(
            grupos,
            jogos.Select(j => new JogoFase(
                j.Id,
                j.Numero,
                j.DataHoraUtc,
                j.Grupo,
                porId[j.MandanteId],
                porId[j.VisitanteId],
                j.GolsMandante,
                j.GolsVisitante,
                j.Estadio,
                j.Cidade)).ToList());
    }
}
