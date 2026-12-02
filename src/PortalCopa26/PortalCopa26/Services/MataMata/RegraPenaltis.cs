namespace PortalCopa26.Services.MataMata;

/// <summary>
/// Placares possíveis em uma disputa de pênaltis oficial (RegrasCopa2026, "Pênaltis"): até 5 cobranças
/// alternadas por seleção, com fim antecipado quando uma não pode mais alcançar a outra, e morte súbita
/// depois. Sendo V os pênaltis do vencedor e P os do perdedor: V ≤ 4 ⇒ V − P ≤ 3; V = 5 ⇒ P ∈ {3, 4};
/// V ≥ 6 ⇒ V − P = 1. Um placar empatado nunca é possível.
/// </summary>
public static class RegraPenaltis
{
    public static bool Possivel(int a, int b)
    {
        if (a < 0 || b < 0 || a == b)
        {
            return false;
        }

        var vencedor = Math.Max(a, b);
        var diferenca = vencedor - Math.Min(a, b);

        return vencedor switch
        {
            <= 4 => diferenca <= 3,
            5 => diferenca <= 2,
            _ => diferenca == 1
        };
    }
}
