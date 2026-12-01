using PortalCopa26.Components.Shared;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Components.Pages.Ranking;

/// <summary>Item do ranking com o nome já normalizado para a busca (calculado uma vez, após a carga).</summary>
public sealed record RankingBuscavel(RankingParticipanteDto Item, string NomeNormalizado);

/// <summary>Regra pura da busca da página Ranking.</summary>
public static class FiltroRanking
{
    /// <summary>Prepara a lista para <see cref="Aplicar"/>, normalizando cada nome uma única vez.</summary>
    public static IReadOnlyList<RankingBuscavel> Preparar(IEnumerable<RankingParticipanteDto> itens) =>
        itens.Select(i => new RankingBuscavel(i, TextoBusca.Normalizar(i.Nome))).ToList();

    /// <summary>
    /// Itens cujo nome ou código FIFA contém <paramref name="texto"/>, sem diferenciar maiúsculas
    /// nem acentos, na ordem original. Texto vazio retorna todos.
    /// </summary>
    public static IReadOnlyList<RankingParticipanteDto> Aplicar(IEnumerable<RankingBuscavel> lista, string? texto)
    {
        var busca = TextoBusca.Normalizar(texto);

        return lista
            .Where(i => busca.Length == 0
                || i.NomeNormalizado.Contains(busca, StringComparison.Ordinal)
                || i.Item.CodigoFifa.Contains(busca, StringComparison.OrdinalIgnoreCase))
            .Select(i => i.Item)
            .ToList();
    }
}
