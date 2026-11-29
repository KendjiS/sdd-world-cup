using PortalCopa26.Models.Dtos;

namespace PortalCopa26.Services;

/// <summary>Consultas da página Seleções.</summary>
public interface ISelecaoService
{
    /// <summary>As 48 seleções em ordem alfabética do nome em português.</summary>
    Task<IReadOnlyList<SelecaoResumoDto>> ObterSelecoesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Elenco da seleção ordenado por posição (Goleiro → Atacante) e depois pelo nome.
    /// Lista vazia para um código inexistente.
    /// </summary>
    Task<IReadOnlyList<JogadorDto>> ObterElencoAsync(string codigoFifa, CancellationToken cancellationToken = default);
}
