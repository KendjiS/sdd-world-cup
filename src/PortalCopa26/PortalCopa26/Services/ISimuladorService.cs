using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>Leitura e gravação da simulação atual da fase de grupos.</summary>
public interface ISimuladorService
{
    /// <summary>
    /// Grupos (A a L) com as seleções e a posição no ranking FIFA, os 72 jogos da fase de grupos em
    /// ordem de data e número e os placares da simulação atual (vazio se ela ainda não existe).
    /// </summary>
    Task<DadosSimuladorDto> ObterDadosAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Grava o placar de um jogo na simulação atual, criando-a se preciso. Com algum lado nulo,
    /// remove o resultado simulado do jogo.
    /// </summary>
    /// <exception cref="ArgumentException">Jogo fora da fase de grupos ou gols fora de 0 a 30.</exception>
    Task SalvarPlacarAsync(int jogoId, int? golsMandante, int? golsVisitante, CancellationToken cancellationToken = default);

    /// <summary>Remove os resultados simulados dos jogos do grupo informado.</summary>
    Task LimparGrupoAsync(string codigoGrupo, CancellationToken cancellationToken = default);

    /// <summary>Remove todos os resultados simulados.</summary>
    Task LimparTudoAsync(CancellationToken cancellationToken = default);
}
