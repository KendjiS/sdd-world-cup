namespace PortalCopa26.Models;

/// <summary>Posição em campo de um jogador.</summary>
public enum Posicao
{
    Goleiro,
    Defensor,
    MeioCampista,
    Atacante
}

/// <summary>Fase da competição em que um jogo é disputado.</summary>
public enum Fase
{
    Grupos,
    SegundaFase,
    Oitavas,
    Quartas,
    Semifinal,
    TerceiroLugar,
    Final
}

/// <summary>Tipo da vaga de um jogo eliminatório definida por um jogo de origem.</summary>
public enum TipoVaga
{
    /// <summary>A vaga é do vencedor do jogo de origem.</summary>
    Vencedor,

    /// <summary>A vaga é do perdedor do jogo de origem (ex.: disputa do 3º lugar).</summary>
    Perdedor
}

/// <summary>País-sede da Copa do Mundo 2026.</summary>
public enum PaisSede
{
    Canada,
    EstadosUnidos,
    Mexico
}
