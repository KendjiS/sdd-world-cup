namespace PortalCopa26.Services.MataMata;

/// <summary>Mensagens de validação do resultado de um jogo eliminatório, usadas pelo serviço e pelo editor.</summary>
public static class MensagensMataMata
{
    public static readonly string Faixa = $"Informe de {PlacarRegras.GolsMinimo} a {PlacarRegras.GolsMaximo}.";
    public const string GolsParciais = "Informe os gols das duas seleções.";
    public const string PenaltisObrigatorios = "Em caso de empate, informe os pênaltis.";
    public const string PenaltisParciais = "Informe os pênaltis das duas seleções.";
    public const string PenaltisEmpatados = "Os pênaltis não podem terminar empatados.";
    public const string PenaltisSemEmpate = "Pênaltis só valem com empate no placar.";
    public const string PenaltisImpossiveis = "Placar de pênaltis impossível em uma disputa oficial.";
    public const string ConfrontoIndefinido = "O confronto ainda não está definido.";
    public const string FalhaGravacao = "Não foi possível salvar o resultado. Tente novamente.";

    /// <summary>
    /// Valida um resultado (todos nulos = remover). Devolve a mensagem do primeiro erro, ou nulo se válido.
    /// </summary>
    public static string? Validar(int? golsMandante, int? golsVisitante, int? penaltisMandante, int? penaltisVisitante)
    {
        if (new[] { golsMandante, golsVisitante, penaltisMandante, penaltisVisitante }
            .Any(v => v is { } n && (n < PlacarRegras.GolsMinimo || n > PlacarRegras.GolsMaximo)))
        {
            return Faixa;
        }

        if ((golsMandante is null) != (golsVisitante is null))
        {
            return GolsParciais;
        }

        var temPenaltis = penaltisMandante is not null || penaltisVisitante is not null;
        var empate = golsMandante is not null && golsMandante == golsVisitante;

        if (!empate)
        {
            return temPenaltis ? PenaltisSemEmpate : null;
        }

        if (!temPenaltis)
        {
            return PenaltisObrigatorios;
        }

        if ((penaltisMandante is null) != (penaltisVisitante is null))
        {
            return PenaltisParciais;
        }

        if (penaltisMandante == penaltisVisitante)
        {
            return PenaltisEmpatados;
        }

        return RegraPenaltis.Possivel(penaltisMandante!.Value, penaltisVisitante!.Value) ? null : PenaltisImpossiveis;
    }
}
