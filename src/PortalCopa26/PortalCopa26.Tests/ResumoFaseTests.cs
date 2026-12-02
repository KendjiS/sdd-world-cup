using PortalCopa26.Components.Pages.MataMata;

namespace PortalCopa26.Tests;

/// <summary>Resumo do cabeçalho das páginas do mata-mata (uma data em Brasília por jogo).</summary>
public class ResumoFaseTests
{
    [Fact]
    public void SemJogos_SoHorariosDeBrasilia() =>
        Assert.Equal("Horários de Brasília", ResumoFase.Texto([]));

    [Fact]
    public void TerceiroLugarEFinal_DoisDiasNoMesmoMes() =>
        Assert.Equal(
            "2 partidas · 18 a 19 de julho de 2026 · horários de Brasília",
            ResumoFase.Texto([new DateOnly(2026, 7, 18), new DateOnly(2026, 7, 19)]));

    [Fact]
    public void SegundaFase_MesesDiferentes()
    {
        var datas = Enumerable.Range(0, 16).Select(i => new DateOnly(2026, 6, 28).AddDays(i % 6)).ToList();

        Assert.Equal("16 partidas · 28 de junho a 3 de julho de 2026 · horários de Brasília", ResumoFase.Texto(datas));
    }

    [Fact]
    public void UmUnicoDia_SemIntervalo() =>
        Assert.Equal("1 partida · 19 de julho de 2026 · horários de Brasília", ResumoFase.Texto([new DateOnly(2026, 7, 19)]));
}
