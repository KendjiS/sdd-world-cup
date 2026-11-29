namespace PortalCopa26.Components.Pages.Grupos;

/// <summary>Resultado informado no editor de um jogo. Os dois gols nulos significam remover o resultado.</summary>
public sealed record ResultadoGrupoArgs(int JogoId, int? GolsMandante, int? GolsVisitante);
