namespace PortalCopa26.Components.Pages.MataMata;

/// <summary>Resultado informado no editor de um jogo eliminatório. Tudo nulo significa remover o resultado.</summary>
public sealed record ResultadoMataMataArgs(
    int JogoId,
    int? GolsMandante,
    int? GolsVisitante,
    int? PenaltisMandante,
    int? PenaltisVisitante);
