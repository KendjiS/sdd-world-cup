using System.Text.Json;

namespace PortalCopa26.Services;

/// <summary>
/// Títulos mundiais conquistados antes de 2026, lidos uma única vez de <c>Data/Seed/titulos_mundiais.json</c>
/// (gerado de <c>./fontes/copa2026_titulos_mundiais.txt</c>). Fica em memória, sem tabela no banco.
/// </summary>
public sealed class TitulosMundiais
{
    public const string NomeArquivo = "titulos_mundiais.json";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly Dictionary<string, IReadOnlyList<int>> _anosPorSelecao;

    /// <summary>Lê o catálogo da pasta <paramref name="seedDirectory"/> (padrão: <c>Data/Seed</c> ao lado da aplicação).</summary>
    /// <exception cref="FileNotFoundException">O arquivo de títulos não existe na pasta.</exception>
    public TitulosMundiais(string? seedDirectory = null)
    {
        var caminho = Path.Combine(seedDirectory ?? Path.Combine(AppContext.BaseDirectory, "Data", "Seed"), NomeArquivo);
        if (!File.Exists(caminho))
        {
            throw new FileNotFoundException($"Arquivo de títulos mundiais não encontrado: {caminho}", caminho);
        }

        var itens = JsonSerializer.Deserialize<List<TituloSeed>>(File.ReadAllText(caminho), JsonOptions) ?? [];
        _anosPorSelecao = itens.ToDictionary(
            t => t.CodigoFifa,
            t => (IReadOnlyList<int>)t.Anos.Order().ToList(),
            StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>Anos das Copas vencidas por seleção (código FIFA), antes de 2026.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<int>> AnosPorSelecao => _anosPorSelecao;

    /// <summary>Quantidade de títulos antes de 2026; 0 para seleção sem título.</summary>
    public int Anteriores(string codigoFifa) =>
        _anosPorSelecao.TryGetValue(codigoFifa, out var anos) ? anos.Count : 0;

    private sealed record TituloSeed(string CodigoFifa, IReadOnlyList<int> Anos);
}
