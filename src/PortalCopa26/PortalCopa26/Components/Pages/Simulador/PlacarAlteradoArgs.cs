namespace PortalCopa26.Components.Pages.Simulador;

/// <summary>Placar válido informado em um jogo (um lado nulo significa campo vazio).</summary>
public sealed record PlacarAlteradoArgs(int JogoId, int? GolsMandante, int? GolsVisitante);
