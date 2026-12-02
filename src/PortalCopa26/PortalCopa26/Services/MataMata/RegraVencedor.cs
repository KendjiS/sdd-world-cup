namespace PortalCopa26.Services.MataMata;

/// <summary>Lado de um jogo.</summary>
public enum LadoJogo
{
    Mandante,
    Visitante
}

/// <summary>
/// Vencedor de um jogo eliminatório (RegrasCopa2026: não há empate no mata-mata). Os gols incluem a
/// prorrogação; com gols iguais, decidem os pênaltis. Sem resultado completo, não há vencedor.
/// </summary>
public static class RegraVencedor
{
    public static LadoJogo? Vencedor(int? golsMandante, int? golsVisitante, int? penaltisMandante, int? penaltisVisitante)
    {
        if (golsMandante is not { } gm || golsVisitante is not { } gv)
        {
            return null;
        }

        if (gm != gv)
        {
            return gm > gv ? LadoJogo.Mandante : LadoJogo.Visitante;
        }

        if (penaltisMandante is { } pm && penaltisVisitante is { } pv && pm != pv)
        {
            return pm > pv ? LadoJogo.Mandante : LadoJogo.Visitante;
        }

        return null;
    }

    public static LadoJogo Oposto(LadoJogo lado) => lado == LadoJogo.Mandante ? LadoJogo.Visitante : LadoJogo.Mandante;
}
