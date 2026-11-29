using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;
using PortalCopa26.Services.Classificacao;

namespace PortalCopa26.Services;

public sealed class GrupoService(IDbContextFactory<PortalCopaDbContext> dbFactory) : IGrupoService
{
    private readonly FaseGruposConsulta fases = new(dbFactory);

    /// <summary>
    /// Monta a página Grupos com o mesmo cálculo do simulador (<see cref="ClassificacaoCalculadora"/>),
    /// mas alimentado só com os placares oficiais de Jogos. Jogo sem os dois gols não conta.
    /// </summary>
    public async Task<GruposPaginaDto> ObterPaginaAsync(CancellationToken cancellationToken = default)
    {
        var dados = await fases.ObterAsync(cancellationToken);

        var grupos = dados.Grupos
            .Select(g => new GrupoSimuladorDto(g.Codigo, g.Selecoes.Select(ParaSimulador).ToList()))
            .ToList();

        var jogos = dados.Jogos
            .Select(j => new JogoSimuladorDto(j.Id, j.Numero, j.DataHoraUtc, j.Grupo, ParaSimulador(j.Mandante), ParaSimulador(j.Visitante)))
            .ToList();

        var placaresOficiais = dados.Jogos
            .Where(j => j.GolsMandante.HasValue && j.GolsVisitante.HasValue)
            .ToDictionary(j => j.Id, j => new PlacarSimuladoDto(j.GolsMandante, j.GolsVisitante));

        var resultado = ClassificacaoCalculadora.Calcular(grupos, jogos, placaresOficiais);

        var jogosPorGrupo = dados.Jogos.ToLookup(j => j.Grupo);

        var paginas = resultado.Grupos
            .Select(classificacao => new GrupoPaginaDto(
                classificacao.Grupo,
                classificacao,
                jogosPorGrupo[classificacao.Grupo]
                    .Select(j => new JogoGrupoDto(
                        j.Id,
                        j.Numero,
                        HorarioBrasilia.ParaBrasilia(j.DataHoraUtc),
                        ParaSimulador(j.Mandante),
                        ParaSimulador(j.Visitante),
                        j.GolsMandante,
                        j.GolsVisitante,
                        j.Estadio,
                        j.Cidade))
                    .ToList()))
            .ToList();

        return new GruposPaginaDto(paginas);
    }

    /// <summary>
    /// Grava o resultado oficial de um jogo da fase de grupos, ou remove-o quando os dois gols são nulos.
    /// Atualiza somente GolsMandante e GolsVisitante, e só nos jogos da fase de grupos.
    /// </summary>
    public async Task SalvarResultadoAsync(int jogoId, int? golsMandante, int? golsVisitante, CancellationToken cancellationToken = default)
    {
        if ((golsMandante is null) != (golsVisitante is null))
        {
            throw new ArgumentException("Informe os gols das duas seleções.");
        }

        foreach (var gols in new[] { golsMandante, golsVisitante })
        {
            if (gols is { } valor && (valor < PlacarRegras.GolsMinimo || valor > PlacarRegras.GolsMaximo))
            {
                throw new ArgumentException($"Informe de {PlacarRegras.GolsMinimo} a {PlacarRegras.GolsMaximo}.");
            }
        }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var atualizados = await db.Jogos
            .Where(j => j.Id == jogoId && j.Fase == Fase.Grupos)
            .ExecuteUpdateAsync(s => s
                .SetProperty(j => j.GolsMandante, golsMandante)
                .SetProperty(j => j.GolsVisitante, golsVisitante), cancellationToken);

        if (atualizados == 0)
        {
            throw new KeyNotFoundException($"O jogo {jogoId} não é um jogo da fase de grupos.");
        }
    }

    private static SelecaoSimuladorDto ParaSimulador(SelecaoClassificavel s) =>
        new(s.Id, s.Nome, s.CodigoFifa, s.PosicaoRanking);

    public async Task<IReadOnlyList<GrupoResumoDto>> ObterGruposAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var grupos = await db.Grupos
            .AsNoTracking()
            .OrderBy(g => g.Codigo)
            .Select(g => new
            {
                g.Codigo,
                // Ordem do seed (fonte oficial), com o cabeça de chave primeiro.
                Selecoes = g.Selecoes
                    .OrderByDescending(s => s.CabecaDeChave)
                    .ThenBy(s => s.Id)
                    .Select(s => new SelecaoGrupoDto(s.Nome, s.CodigoFifa, s.CabecaDeChave))
                    .ToList(),
            })
            .ToListAsync(cancellationToken);

        return grupos
            .Select(g => new GrupoResumoDto(g.Codigo, g.Selecoes))
            .ToList();
    }
}
