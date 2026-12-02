using PortalCopa26.Components.Shared;

namespace PortalCopa26.Components.Pages.MataMata;

/// <summary>Resumo do cabeçalho das páginas do mata-mata, calculado a partir dos jogos carregados.</summary>
public static class ResumoFase
{
    /// <summary>
    /// Ex.: "16 partidas · 28 de junho a 3 de julho de 2026 · horários de Brasília" ou "2 partidas · 18 a 19 de julho
    /// de 2026 · …". Recebe uma data (Brasília) por jogo, com repetições; sem jogos, "Horários de Brasília".
    /// </summary>
    public static string Texto(IReadOnlyList<DateOnly> datasDosJogos)
    {
        if (datasDosJogos.Count == 0)
        {
            return "Horários de Brasília";
        }

        var total = datasDosJogos.Count;
        var primeiro = datasDosJogos.Min();
        var ultimo = datasDosJogos.Max();
        var periodo = primeiro == ultimo
            ? FormatoPtBr.DiaMes(primeiro)
            : primeiro.Month == ultimo.Month
                ? $"{primeiro.Day} a {FormatoPtBr.DiaMes(ultimo)}"
                : $"{FormatoPtBr.DiaMes(primeiro)} a {FormatoPtBr.DiaMes(ultimo)}";

        return $"{total} {(total == 1 ? "partida" : "partidas")} · {periodo} de {ultimo.Year} · horários de Brasília";
    }
}
