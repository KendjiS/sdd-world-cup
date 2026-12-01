using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace PortalCopa26.Tests;

/// <summary>O ranking FIFA carregado pelo seed é idêntico ao arquivo oficial em ./fontes.</summary>
public partial class RankingSeedTests
{
    private const string ArquivoOficial = "copa2026_ranking_fifa.txt";

    // Posição no início, pontuação decimal no fim e o nome no meio. Não depende de tab entre
    // o nome e a pontuação: a linha 39 do arquivo oficial é "39\tRepública Tcheca1510.15".
    [GeneratedRegex(@"^(\d+)\s+(.+?)\s*(\d+\.\d+)$")]
    private static partial Regex LinhaRanking();

    [Fact]
    public void ArquivoOficial_98LinhasComRepublicaTchecaNa39()
    {
        var linhas = LerArquivoOficial();

        Assert.Equal(98, linhas.Count);
        Assert.Equal((39, "República Tcheca", 1510.15m), linhas[38]);
    }

    [Fact]
    public async Task Seed_IgualAoArquivoOficial()
    {
        await using var banco = await BancoDeTeste.CriarAsync();
        await using var contexto = banco.CriarContexto();

        var carregado = (await contexto.RankingFifa.AsNoTracking().ToListAsync())
            .OrderBy(r => r.Posicao)
            .Select(r => (r.Posicao, r.NomeSelecao, r.Pontos))
            .ToList();

        Assert.Equal(LerArquivoOficial(), carregado);
    }

    private static List<(int Posicao, string Nome, decimal Pontos)> LerArquivoOficial()
    {
        var linhas = File.ReadAllLines(LocalizarArquivoOficial())
            .Skip(1) // cabeçalho
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToList();

        return linhas.Select(linha =>
        {
            var m = LinhaRanking().Match(linha.Trim());
            Assert.True(m.Success, $"Linha do ranking fora do formato esperado: '{linha}'");
            return (
                int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture),
                m.Groups[2].Value.Trim(),
                decimal.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture));
        }).ToList();
    }

    /// <summary>Sobe a partir da pasta de execução dos testes até achar <c>fontes/</c>.</summary>
    private static string LocalizarArquivoOficial()
    {
        for (var pasta = new DirectoryInfo(AppContext.BaseDirectory); pasta is not null; pasta = pasta.Parent)
        {
            var caminho = Path.Combine(pasta.FullName, "fontes", ArquivoOficial);
            if (File.Exists(caminho))
            {
                return caminho;
            }
        }

        throw new FileNotFoundException($"Arquivo oficial '{ArquivoOficial}' não encontrado subindo a partir de {AppContext.BaseDirectory}.");
    }
}
