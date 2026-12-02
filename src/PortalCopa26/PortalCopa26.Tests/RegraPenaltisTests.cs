using PortalCopa26.Services.MataMata;

namespace PortalCopa26.Tests;

public class RegraPenaltisTests
{
    [Theory]
    [InlineData(4, 0)]
    [InlineData(5, 2)]
    [InlineData(7, 5)]
    [InlineData(0, 4)]
    [InlineData(2, 5)]
    [InlineData(5, 7)]
    [InlineData(3, 3)]
    public void PlacarImpossivel(int a, int b) => Assert.False(RegraPenaltis.Possivel(a, b));

    [Theory]
    [InlineData(3, 0)]
    [InlineData(4, 1)]
    [InlineData(5, 3)]
    [InlineData(5, 4)]
    [InlineData(8, 7)]
    [InlineData(0, 3)]
    [InlineData(1, 4)]
    [InlineData(3, 5)]
    [InlineData(4, 5)]
    [InlineData(7, 8)]
    public void PlacarPossivel(int a, int b) => Assert.True(RegraPenaltis.Possivel(a, b));

    [Fact]
    public void RegraIgualAEnumeracaoDasDisputas_De0a30()
    {
        var possiveis = EnumerarDisputas(30);

        for (var a = 0; a <= 30; a++)
        {
            for (var b = 0; b <= 30; b++)
            {
                Assert.True(possiveis.Contains((a, b)) == RegraPenaltis.Possivel(a, b), $"{a} x {b}");
            }
        }
    }

    /// <summary>
    /// Simula cobrança por cobrança: o primeiro lado cobra antes, até 5 cobranças cada, com fim antecipado
    /// quando um lado não alcança mais o outro; empatado após 5, segue em morte súbita (rodadas completas).
    /// Devolve os placares finais (primeiro lado, segundo lado) até o limite informado.
    /// </summary>
    private static HashSet<(int, int)> EnumerarDisputas(int limite)
    {
        var finais = new HashSet<(int, int)>();
        var visitados = new HashSet<(int, int, int, int)>();
        var pendentes = new Stack<(int A, int B, int KA, int KB)>();
        pendentes.Push((0, 0, 0, 0));

        while (pendentes.Count > 0)
        {
            var estado = pendentes.Pop();
            var (a, b, ka, kb) = estado;

            // Placar acima do limite, ou cobranças além das necessárias para chegar a ele, não geram placar novo.
            if (a > limite || b > limite || ka > limite + 5 || !visitados.Add(estado))
            {
                continue;
            }

            if (ka <= 5 && kb <= 5)
            {
                if (a > b + (5 - kb) || b > a + (5 - ka) || (ka == 5 && kb == 5 && a != b))
                {
                    finais.Add((a, b));
                    continue;
                }
            }
            else if (ka == kb && a != b)
            {
                finais.Add((a, b));
                continue;
            }

            if (ka == kb)
            {
                pendentes.Push((a, b, ka + 1, kb));
                pendentes.Push((a + 1, b, ka + 1, kb));
            }
            else
            {
                pendentes.Push((a, b, ka, kb + 1));
                pendentes.Push((a, b + 1, ka, kb + 1));
            }
        }

        // Quem cobra primeiro não muda os placares possíveis: inclui o espelho de cada placar.
        foreach (var (a, b) in finais.ToList())
        {
            finais.Add((b, a));
        }

        return finais;
    }
}
