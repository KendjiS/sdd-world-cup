using PortalCopa26.Models;

namespace PortalCopa26.Services.MataMata;

/// <summary>
/// Vaga de um jogo para o resolvedor: seleção gravada (Segunda Fase) ou referência ao jogo de origem
/// (fases seguintes). <see cref="Descricao"/> é o texto exibido enquanto a vaga está indefinida.
/// </summary>
public sealed record VagaChave(int? SelecaoId, int? JogoOrigemId, TipoVaga? Tipo, string? Descricao);

/// <summary>Jogo eliminatório com o mínimo necessário para resolver o chaveamento.</summary>
public sealed record JogoChave(
    int Id,
    VagaChave Mandante,
    VagaChave Visitante,
    int? GolsMandante,
    int? GolsVisitante,
    int? PenaltisMandante,
    int? PenaltisVisitante);

/// <summary>Jogo com os participantes resolvidos (seleção ou nula) e o vencedor/perdedor, se houver.</summary>
public sealed record JogoResolvido(
    int Id,
    int? MandanteId,
    int? VisitanteId,
    string? DescricaoMandante,
    string? DescricaoVisitante,
    LadoJogo? LadoVencedor)
{
    public bool ConfrontoDefinido => MandanteId is not null && VisitanteId is not null;

    public int? VencedorId => LadoVencedor switch
    {
        LadoJogo.Mandante => MandanteId,
        LadoJogo.Visitante => VisitanteId,
        _ => null
    };

    public int? PerdedorId => LadoVencedor switch
    {
        LadoJogo.Mandante => VisitanteId,
        LadoJogo.Visitante => MandanteId,
        _ => null
    };
}

/// <summary>
/// Resolve o chaveamento do mata-mata sem regra por fase: cada vaga com jogo de origem recebe o vencedor
/// (ou perdedor) desse jogo, seguindo as referências em qualquer profundidade. Nada é persistido.
/// </summary>
public static class ResolvedorChaveamento
{
    /// <summary>Resolve todos os <paramref name="jogos"/>; as origens referenciadas devem estar na lista.</summary>
    /// <exception cref="InvalidOperationException">Ciclo de origens ou origem ausente da lista.</exception>
    public static IReadOnlyDictionary<int, JogoResolvido> Resolver(IEnumerable<JogoChave> jogos)
    {
        var porId = jogos.ToDictionary(j => j.Id);
        var resolvidos = new Dictionary<int, JogoResolvido>();
        var emResolucao = new HashSet<int>();

        foreach (var id in porId.Keys)
        {
            Resolver(id, porId, resolvidos, emResolucao);
        }

        return resolvidos;
    }

    private static JogoResolvido Resolver(
        int id,
        Dictionary<int, JogoChave> porId,
        Dictionary<int, JogoResolvido> resolvidos,
        HashSet<int> emResolucao)
    {
        if (resolvidos.TryGetValue(id, out var pronto))
        {
            return pronto;
        }

        if (!porId.TryGetValue(id, out var jogo))
        {
            throw new InvalidOperationException($"Jogo de origem {id} não está entre os jogos do mata-mata.");
        }

        if (!emResolucao.Add(id))
        {
            throw new InvalidOperationException($"Ciclo de jogos de origem envolvendo o jogo {id}.");
        }

        var mandante = Participante(jogo.Mandante, porId, resolvidos, emResolucao);
        var visitante = Participante(jogo.Visitante, porId, resolvidos, emResolucao);

        // Só há vencedor com o confronto definido: um placar sem as duas seleções não decide nada.
        var vencedor = mandante is not null && visitante is not null
            ? RegraVencedor.Vencedor(jogo.GolsMandante, jogo.GolsVisitante, jogo.PenaltisMandante, jogo.PenaltisVisitante)
            : null;

        var resolvido = new JogoResolvido(
            id, mandante, visitante, jogo.Mandante.Descricao, jogo.Visitante.Descricao, vencedor);

        emResolucao.Remove(id);
        resolvidos[id] = resolvido;
        return resolvido;
    }

    private static int? Participante(
        VagaChave vaga,
        Dictionary<int, JogoChave> porId,
        Dictionary<int, JogoResolvido> resolvidos,
        HashSet<int> emResolucao)
    {
        if (vaga.JogoOrigemId is not { } origemId)
        {
            return vaga.SelecaoId;
        }

        var origem = Resolver(origemId, porId, resolvidos, emResolucao);
        return vaga.Tipo == TipoVaga.Perdedor ? origem.PerdedorId : origem.VencedorId;
    }
}
