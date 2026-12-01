using System.Globalization;
using System.Text;

namespace PortalCopa26.Components.Shared;

/// <summary>Normalização de texto para as buscas das páginas: sem acentos e em minúsculas.</summary>
public static class TextoBusca
{
    /// <summary>Sem acentos e em minúsculas (FormD sem marcas diacríticas). Nulo ou em branco vira vazio.</summary>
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
}
