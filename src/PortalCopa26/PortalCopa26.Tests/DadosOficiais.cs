using System.Text.Json;
using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Tests;

/// <summary>
/// Grupos e jogos oficiais da fase de grupos lidos dos mesmos JSON do seed da aplicação
/// (gerados a partir de ../fontes). Ids de seleção são atribuídos na ordem do arquivo e
/// o id do jogo é o seu número oficial.
/// </summary>
internal static class DadosOficiais
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private static readonly Lazy<(IReadOnlyList<GrupoSimuladorDto> Grupos, IReadOnlyList<JogoSimuladorDto> Jogos)> Dados = new(Carregar);

    public static IReadOnlyList<GrupoSimuladorDto> Grupos => Dados.Value.Grupos;

    public static IReadOnlyList<JogoSimuladorDto> Jogos => Dados.Value.Jogos;

    public static GrupoSimuladorDto Grupo(string codigo) => Grupos.Single(g => g.Codigo == codigo);

    public static IReadOnlyList<JogoSimuladorDto> JogosDo(string codigo) => Jogos.Where(j => j.Grupo == codigo).ToList();

    /// <summary>Jogo do grupo entre as duas seleções, qualquer que seja o mando.</summary>
    public static JogoSimuladorDto Jogo(string codigoA, string codigoB) =>
        Jogos.Single(j =>
            (j.Mandante.CodigoFifa == codigoA && j.Visitante.CodigoFifa == codigoB) ||
            (j.Mandante.CodigoFifa == codigoB && j.Visitante.CodigoFifa == codigoA));

    private static (IReadOnlyList<GrupoSimuladorDto>, IReadOnlyList<JogoSimuladorDto>) Carregar()
    {
        var selecoes = Ler<SelecaoSeed>("selecoes.json");
        var ranking = Ler<RankingSeed>("ranking.json")
            .Where(r => r.Selecao is not null)
            .ToDictionary(r => r.Selecao!, r => r.Posicao);

        var porCodigo = selecoes
            .Select((s, i) => new SelecaoSimuladorDto(
                i + 1, s.Nome, s.CodigoFifa, ranking.TryGetValue(s.CodigoFifa, out var pos) ? pos : null))
            .ToDictionary(s => s.CodigoFifa);

        var grupos = selecoes
            .GroupBy(s => s.Grupo)
            .OrderBy(g => g.Key)
            .Select(g => new GrupoSimuladorDto(
                g.Key,
                g.OrderByDescending(s => s.CabecaDeChave).Select(s => porCodigo[s.CodigoFifa]).ToList()))
            .ToList();

        var jogos = Ler<JogoSeed>("jogos.json")
            .Where(j => j.Fase == "Grupos")
            .OrderBy(j => j.DataHoraUtc).ThenBy(j => j.Numero)
            .Select(j => new JogoSimuladorDto(
                j.Numero, j.Numero, j.DataHoraUtc, j.Grupo!, porCodigo[j.Mandante!], porCodigo[j.Visitante!]))
            .ToList();

        return (grupos, jogos);
    }

    private static List<T> Ler<T>(string arquivo)
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", arquivo);
        return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(caminho), Json)
            ?? throw new InvalidOperationException($"Arquivo de seed vazio: {arquivo}");
    }

    private sealed record SelecaoSeed(string CodigoFifa, string Nome, string Grupo, bool CabecaDeChave);

    private sealed record RankingSeed(int Posicao, string? Selecao);

    private sealed record JogoSeed(int Numero, string Fase, string? Grupo, DateTime DataHoraUtc, string? Mandante, string? Visitante);
}
