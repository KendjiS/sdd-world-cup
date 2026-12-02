using PortalCopa26.Models;
using PortalCopa26.Services.MataMata;

namespace PortalCopa26.Tests;

/// <summary>Regras puras do mata-mata: vencedor de um jogo e resolução das vagas pelo jogo de origem.</summary>
public class ResolvedorChaveamentoTests
{
    private const int BRA = 1, JPN = 2, CIV = 3, NOR = 4;

    [Fact]
    public void Vencedor_NosGols() =>
        Assert.Equal(LadoJogo.Mandante, RegraVencedor.Vencedor(2, 1, null, null));

    [Fact]
    public void Vencedor_NosPenaltis() =>
        Assert.Equal(LadoJogo.Visitante, RegraVencedor.Vencedor(1, 1, 4, 5));

    [Theory]
    [InlineData(null, null, null, null)]
    [InlineData(1, null, null, null)]
    [InlineData(1, 1, null, null)]
    [InlineData(1, 1, 3, 3)]
    public void SemVencedor(int? gm, int? gv, int? pm, int? pv) =>
        Assert.Null(RegraVencedor.Vencedor(gm, gv, pm, pv));

    [Fact]
    public void VagaDeVencedor_RecebeOVencedorDaOrigem()
    {
        var r = ResolvedorChaveamento.Resolver(
        [
            Fixo(9, BRA, JPN, 2, 0),
            Fixo(10, CIV, NOR),
            Derivado(100, (9, TipoVaga.Vencedor), (10, TipoVaga.Vencedor)),
        ]);

        Assert.Equal(BRA, r[100].MandanteId);
        Assert.Null(r[100].VisitanteId);
        Assert.Equal("Venc. 10", r[100].DescricaoVisitante);
        Assert.False(r[100].ConfrontoDefinido);
    }

    [Fact]
    public void VagaDePerdedor_RecebeOPerdedorDaOrigem()
    {
        var r = ResolvedorChaveamento.Resolver(
        [
            Fixo(9, BRA, JPN, 1, 1, 4, 5),
            Fixo(10, CIV, NOR, 0, 3),
            Derivado(103, (9, TipoVaga.Perdedor), (10, TipoVaga.Perdedor)),
        ]);

        Assert.Equal(BRA, r[103].MandanteId);
        Assert.Equal(CIV, r[103].VisitanteId);
        Assert.True(r[103].ConfrontoDefinido);
    }

    [Fact]
    public void OrigemSemResultado_VagaIndefinida()
    {
        var r = ResolvedorChaveamento.Resolver(
        [
            Fixo(1, BRA, JPN),
            Fixo(2, CIV, NOR),
            Derivado(100, (1, TipoVaga.Vencedor), (2, TipoVaga.Vencedor), 3, 0),
        ]);

        Assert.Null(r[100].MandanteId);
        Assert.Null(r[100].LadoVencedor); // placar sem confronto definido não decide nada
    }

    [Fact]
    public void EncadeamentoEmDoisNiveis()
    {
        var r = ResolvedorChaveamento.Resolver(
        [
            Derivado(300, (200, TipoVaga.Vencedor), (201, TipoVaga.Vencedor)),
            Fixo(1, BRA, JPN, 0, 1),
            Fixo(2, CIV, NOR, 2, 0),
            Derivado(200, (1, TipoVaga.Vencedor), (2, TipoVaga.Vencedor), 1, 1, 3, 2),
            Fixo(201, BRA, NOR),
        ]);

        Assert.Equal(JPN, r[200].MandanteId);
        Assert.Equal(CIV, r[200].VisitanteId);
        Assert.Equal(JPN, r[300].MandanteId);
    }

    [Fact]
    public void CicloDeOrigens_GeraErro()
    {
        Assert.Throws<InvalidOperationException>(() => ResolvedorChaveamento.Resolver(
        [
            Derivado(1, (2, TipoVaga.Vencedor), (2, TipoVaga.Perdedor)),
            Derivado(2, (1, TipoVaga.Vencedor), (1, TipoVaga.Perdedor)),
        ]));
    }

    private static JogoChave Fixo(int id, int mandante, int visitante, int? gm = null, int? gv = null, int? pm = null, int? pv = null) =>
        new(id, new VagaChave(mandante, null, null, null), new VagaChave(visitante, null, null, null), gm, gv, pm, pv);

    private static JogoChave Derivado(
        int id, (int Jogo, TipoVaga Tipo) mandante, (int Jogo, TipoVaga Tipo) visitante,
        int? gm = null, int? gv = null, int? pm = null, int? pv = null) =>
        new(id, Vaga(mandante), Vaga(visitante), gm, gv, pm, pv);

    private static VagaChave Vaga((int Jogo, TipoVaga Tipo) origem) =>
        new(null, origem.Jogo, origem.Tipo, $"{(origem.Tipo == TipoVaga.Vencedor ? "Venc." : "Perd.")} {origem.Jogo}");
}
