using Microsoft.EntityFrameworkCore;
using System.Globalization;
using PortalCopa26.Data;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

public sealed class RankingFifaService(IDbContextFactory<PortalCopaDbContext> dbFactory) : IRankingFifaService
{
    public async Task<IReadOnlyList<RankingItemDto>> ObterTopAsync(int quantidade, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantidade);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        return await db.RankingFifa
            .AsNoTracking()
            .OrderBy(r => r.Posicao)
            .Take(quantidade)
            .Select(r => new RankingItemDto(
                r.Posicao,
                r.NomeSelecao,
                r.Selecao != null ? r.Selecao.CodigoFifa : null,
                r.Pontos))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RankingParticipanteDto>> ObterParticipantesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        // Parte das seleções (e não do ranking) para incluir as participantes ausentes das fontes do ranking.
        // O nome exibido é o do cadastro de seleções, consistente com as demais páginas.
        var participantes = await db.Selecoes
            .AsNoTracking()
            .Select(s => new
            {
                s.Nome,
                s.CodigoFifa,
                Grupo = s.Grupo!.Codigo,
                Ranking = db.RankingFifa
                    .Where(r => r.SelecaoId == s.Id)
                    .Select(r => new { r.Posicao, r.Pontos })
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        // Ordenação em memória: são 48 itens e o SQLite não compara com a cultura pt-BR.
        var comparadorNome = StringComparer.Create(CultureInfo.GetCultureInfo("pt-BR"), ignoreCase: false);

        return participantes
            .OrderBy(p => p.Ranking is null)
            .ThenBy(p => p.Ranking?.Posicao)
            .ThenBy(p => p.Nome, comparadorNome)
            .Select(p => new RankingParticipanteDto(p.Ranking?.Posicao, p.Nome, p.CodigoFifa, p.Ranking?.Pontos, p.Grupo))
            .ToList();
    }
}
