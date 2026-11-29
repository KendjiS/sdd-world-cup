namespace PortalCopa26.Models;

/// <summary>Texto de exibição de cada posição em campo.</summary>
public static class PosicaoExtensions
{
    public static string ParaTexto(this Posicao posicao) => posicao switch
    {
        Posicao.Goleiro => "Goleiro",
        Posicao.Defensor => "Defensor",
        Posicao.MeioCampista => "Meio-campista",
        Posicao.Atacante => "Atacante",
        _ => throw new ArgumentOutOfRangeException(nameof(posicao), posicao, null),
    };
}
