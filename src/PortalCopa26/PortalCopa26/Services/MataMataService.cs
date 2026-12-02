using Microsoft.EntityFrameworkCore;
using PortalCopa26.Data;
using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;
using PortalCopa26.Services.MataMata;

namespace PortalCopa26.Services;

public sealed class MataMataService(
    IDbContextFactory<PortalCopaDbContext> dbFactory,
    MataMataGravacaoLock gravacaoLock) : IMataMataService
{
    /// <summary>
    /// Fases cujo resultado pode ser registrado: todo o mata-mata, da Segunda Fase à Final, incluindo a disputa
    /// do 3º lugar. Só os jogos da fase de grupos ficam de fora (têm registro próprio).
    /// </summary>
    public static readonly IReadOnlySet<Fase> FasesComRegistro = new HashSet<Fase>
    {
        Fase.SegundaFase, Fase.Oitavas, Fase.Quartas, Fase.Semifinal, Fase.TerceiroLugar, Fase.Final
    };

    public async Task<IReadOnlyList<DiaJogosMataMataDto>> ObterFaseAsync(Fase fase, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var jogos = await db.Jogos.AsNoTracking()
            .Where(j => j.Fase != Fase.Grupos)
            .Include(j => j.Estadio)
            .ToListAsync(cancellationToken);
        var selecoes = await db.Selecoes.AsNoTracking()
            .ToDictionaryAsync(s => s.Id, s => new LadoJogoDto(s.Nome, s.CodigoFifa), cancellationToken);

        var resolvidos = ResolvedorChaveamento.Resolver(jogos.Select(ParaChave));

        return jogos
            .Where(j => j.Fase == fase)
            .OrderBy(j => j.DataHoraUtc)
            .ThenBy(j => j.Numero)
            .Select(j => ParaDto(j, resolvidos[j.Id], selecoes))
            .GroupBy(j => DateOnly.FromDateTime(j.Resumo.DataHoraBrasilia))
            .Select(g => new DiaJogosMataMataDto(g.Key, g.ToList()))
            .ToList();
    }

    public async Task SalvarResultadoAsync(
        int jogoId,
        int? golsMandante,
        int? golsVisitante,
        int? penaltisMandante,
        int? penaltisVisitante,
        CancellationToken cancellationToken = default)
    {
        if (MensagensMataMata.Validar(golsMandante, golsVisitante, penaltisMandante, penaltisVisitante) is { } erro)
        {
            throw new ArgumentException(erro);
        }

        using var _ = await gravacaoLock.AdquirirAsync(cancellationToken);
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transacao = await db.Database.BeginTransactionAsync(cancellationToken);

        var jogos = await db.Jogos.Where(j => j.Fase != Fase.Grupos).ToListAsync(cancellationToken);
        var jogo = jogos.SingleOrDefault(j => j.Id == jogoId);
        if (jogo is null || !FasesComRegistro.Contains(jogo.Fase))
        {
            throw new KeyNotFoundException($"O jogo {jogoId} não é um jogo eliminatório com registro liberado.");
        }

        var antes = ResolvedorChaveamento.Resolver(jogos.Select(ParaChave));
        var removendo = golsMandante is null;
        if (!removendo && !antes[jogoId].ConfrontoDefinido)
        {
            throw new InvalidOperationException(MensagensMataMata.ConfrontoIndefinido);
        }

        jogo.GolsMandante = golsMandante;
        jogo.GolsVisitante = golsVisitante;
        jogo.PenaltisMandante = penaltisMandante;
        jogo.PenaltisVisitante = penaltisVisitante;

        LimparDependentesComConfrontoAlterado(jogos, antes, jogoId);

        await db.SaveChangesAsync(cancellationToken);
        await transacao.CommitAsync(cancellationToken);
    }

    /// <summary>
    /// Remove o resultado de todo jogo (exceto o editado) cujo par de participantes mudou em relação a
    /// <paramref name="antes"/>, repetindo até estabilizar: limpar um jogo tira o vencedor dele e pode mudar
    /// os confrontos seguintes. Placar novo com o mesmo vencedor não muda nenhum par e nada é limpo.
    /// </summary>
    private static void LimparDependentesComConfrontoAlterado(
        List<Jogo> jogos, IReadOnlyDictionary<int, JogoResolvido> antes, int jogoEditadoId)
    {
        bool limpou;
        do
        {
            limpou = false;
            var depois = ResolvedorChaveamento.Resolver(jogos.Select(ParaChave));

            foreach (var jogo in jogos.Where(j => j.Id != jogoEditadoId && TemResultado(j)))
            {
                var a = antes[jogo.Id];
                var d = depois[jogo.Id];
                if (a.MandanteId != d.MandanteId || a.VisitanteId != d.VisitanteId)
                {
                    jogo.GolsMandante = null;
                    jogo.GolsVisitante = null;
                    jogo.PenaltisMandante = null;
                    jogo.PenaltisVisitante = null;
                    limpou = true;
                }
            }
        }
        while (limpou);
    }

    private static bool TemResultado(Jogo j) =>
        j.GolsMandante is not null || j.GolsVisitante is not null || j.PenaltisMandante is not null || j.PenaltisVisitante is not null;

    private static JogoChave ParaChave(Jogo j) => new(
        j.Id,
        new VagaChave(j.SelecaoMandanteId, j.JogoOrigemMandanteId, j.TipoVagaMandante, j.DescricaoMandante),
        new VagaChave(j.SelecaoVisitanteId, j.JogoOrigemVisitanteId, j.TipoVagaVisitante, j.DescricaoVisitante),
        j.GolsMandante,
        j.GolsVisitante,
        j.PenaltisMandante,
        j.PenaltisVisitante);

    private static JogoMataMataDto ParaDto(Jogo j, JogoResolvido r, IReadOnlyDictionary<int, LadoJogoDto> selecoes)
    {
        var resumo = new JogoResumoDto(
            j.Numero,
            j.Fase,
            j.Rotulo,
            null,
            HorarioBrasilia.ParaBrasilia(j.DataHoraUtc),
            new EstadioResumoDto(j.Estadio!.Nome, j.Estadio.Cidade, j.Estadio.Pais, j.Estadio.Capacidade),
            Lado(r.MandanteId, r.DescricaoMandante, selecoes),
            Lado(r.VisitanteId, r.DescricaoVisitante, selecoes));

        return new JogoMataMataDto(
            j.Id, resumo, j.GolsMandante, j.GolsVisitante, j.PenaltisMandante, j.PenaltisVisitante, r.LadoVencedor);
    }

    private static LadoJogoDto Lado(int? selecaoId, string? descricao, IReadOnlyDictionary<int, LadoJogoDto> selecoes) =>
        selecaoId is { } id ? selecoes[id] : new LadoJogoDto(descricao ?? "A definir", null);
}
