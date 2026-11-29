using System.Globalization;
using System.Text;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Components.Pages.Selecoes;

/// <summary>Seleção com o nome já normalizado para a busca (calculado uma vez, após a carga).</summary>
public sealed record SelecaoBuscavel(SelecaoResumoDto Selecao, string NomeNormalizado);

/// <summary>Regra pura da busca e do filtro por grupo da página Seleções.</summary>
public static class FiltroSelecoes
{
    /// <summary>Sem acentos e em minúsculas (FormD sem marcas diacríticas).</summary>
    public static string Normalizar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return string.Empty;
        }

        var decomposto = texto.Trim().Normalize(NormalizationForm.FormD);
        var semAcento = new StringBuilder(decomposto.Length);
        foreach (var c in decomposto)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                semAcento.Append(c);
            }
        }

        return semAcento.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
    }

    /// <summary>Prepara a lista para <see cref="Aplicar"/>, normalizando cada nome uma única vez.</summary>
    public static IReadOnlyList<SelecaoBuscavel> Preparar(IEnumerable<SelecaoResumoDto> selecoes) =>
        selecoes.Select(s => new SelecaoBuscavel(s, Normalizar(s.Nome))).ToList();

    /// <summary>
    /// Seleções cujo nome ou código FIFA contém <paramref name="texto"/> (sem diferenciar
    /// maiúsculas nem acentos) E que pertencem a <paramref name="grupo"/>. Grupo nulo ou vazio = "Todos".
    /// </summary>
    public static IReadOnlyList<SelecaoResumoDto> Aplicar(IEnumerable<SelecaoBuscavel> lista, string? texto, string? grupo)
    {
        var busca = Normalizar(texto);

        return lista
            .Where(s => string.IsNullOrEmpty(grupo) || s.Selecao.Grupo == grupo)
            .Where(s => busca.Length == 0
                || s.NomeNormalizado.Contains(busca, StringComparison.Ordinal)
                || s.Selecao.CodigoFifa.Contains(busca, StringComparison.OrdinalIgnoreCase))
            .Select(s => s.Selecao)
            .ToList();
    }
}
