using PortalCopa26.Services.MataMata;

namespace PortalCopa26.Models.Dtos;

/// <summary>
/// Jogo eliminatório com o confronto já resolvido pelos jogos de origem. <see cref="Resumo"/> traz os lados
/// (seleção ou descrição da vaga), o horário de Brasília e o estádio, no formato do card de jogo.
/// </summary>
public sealed record JogoMataMataDto(
    int Id,
    JogoResumoDto Resumo,
    int? GolsMandante,
    int? GolsVisitante,
    int? PenaltisMandante,
    int? PenaltisVisitante,
    LadoJogo? LadoVencedor)
{
    /// <summary>As duas seleções estão definidas: o resultado pode ser informado.</summary>
    public bool Editavel => Resumo.Mandante.Definido && Resumo.Visitante.Definido;

    public bool TemResultado => GolsMandante is not null && GolsVisitante is not null;

    public bool DecididoNosPenaltis => PenaltisMandante is not null && PenaltisVisitante is not null;
}

/// <summary>Jogos eliminatórios de um mesmo dia (data em Brasília), em ordem de horário.</summary>
public sealed record DiaJogosMataMataDto(DateOnly Data, IReadOnlyList<JogoMataMataDto> Jogos);
