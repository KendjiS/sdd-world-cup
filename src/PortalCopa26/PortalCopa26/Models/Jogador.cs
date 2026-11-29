namespace PortalCopa26.Models;

/// <summary>Jogador convocado por uma seleção.</summary>
public class Jogador
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public Posicao Posicao { get; set; }

    /// <summary>Idade; nula quando as fontes não informam.</summary>
    public int? Idade { get; set; }

    /// <summary>Gols marcados pela seleção; nulo quando as fontes não informam.</summary>
    public int? Gols { get; set; }

    /// <summary>Número de Copas do Mundo disputadas (0 quando não informado).</summary>
    public int ParticipacoesCopas { get; set; }

    /// <summary>
    /// Verdadeiro para jogadores complementares gerados para completar um elenco oficial
    /// incompleto nas fontes; falso para jogadores vindos das fontes oficiais.
    /// </summary>
    public bool Gerado { get; set; }

    public int SelecaoId { get; set; }

    public Selecao? Selecao { get; set; }
}
