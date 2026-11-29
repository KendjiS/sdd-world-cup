using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

public sealed class SelecaoService(IDbContextFactory<PortalCopaDbContext> dbFactory) : ISelecaoService
{
    /// <summary>
    /// Ordem alfabética do português, em memória: a ordenação do SQLite não trata acentos
    /// ("África" e "Éderson" iriam para o fim).
    /// </summary>
    private static readonly StringComparer OrdemPtBr = StringComparer.Create(new CultureInfo("pt-BR"), ignoreCase: true);

    public async Task<IReadOnlyList<SelecaoResumoDto>> ObterSelecoesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var ranking = await db.RankingFifa
            .AsNoTracking()
            .Where(r => r.SelecaoId != null)
            .ToDictionaryAsync(r => r.SelecaoId!.Value, r => r.Posicao, cancellationToken);

        var selecoes = await db.Selecoes
            .AsNoTracking()
            .Select(s => new { s.Id, s.CodigoFifa, s.Nome, Grupo = s.Grupo!.Codigo, s.Tecnico })
            .ToListAsync(cancellationToken);

        return selecoes
            .Select(s => new SelecaoResumoDto(
                s.CodigoFifa, s.Nome, s.Grupo, s.Tecnico, ranking.TryGetValue(s.Id, out var posicao) ? posicao : null))
            .OrderBy(s => s.Nome, OrdemPtBr)
            .ToList();
    }

    public async Task<IReadOnlyList<JogadorDto>> ObterElencoAsync(string codigoFifa, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var jogadores = await db.Jogadores
            .AsNoTracking()
            .Where(j => j.Selecao!.CodigoFifa == codigoFifa)
            .ToListAsync(cancellationToken);

        return jogadores
            .OrderBy(j => j.Posicao)
            .ThenBy(j => j.Nome, OrdemPtBr)
            .Select(j => new JogadorDto(j.Nome, j.Posicao.ParaTexto(), j.Idade, j.Gols, j.ParticipacoesCopas, j.Gerado))
            .ToList();
    }
}
