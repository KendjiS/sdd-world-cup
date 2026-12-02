using PortalCopa26.Models;
using PortalCopa26.Models.Dtos;
using PortalCopa26.Services.MataMata;

namespace PortalCopa26.Services;

/// <summary>
/// Monta a página Final sobre <see cref="IMataMataService"/> (mesmo chaveamento das demais fases) e o catálogo de
/// <see cref="TitulosMundiais"/>. O campeão é o vencedor da Final, calculado a cada consulta e nunca gravado.
/// </summary>
public sealed class FinalCopaService(IMataMataService mataMata, TitulosMundiais titulos) : IFinalCopaService
{
    public async Task<FinalCopaDto> ObterAsync(CancellationToken cancellationToken = default)
    {
        var terceiro = await UnicoJogoAsync(Fase.TerceiroLugar, cancellationToken);
        var final = await UnicoJogoAsync(Fase.Final, cancellationToken);

        return new FinalCopaDto(terceiro, final, Campeao(final));
    }

    private CampeaoDto? Campeao(JogoMataMataDto final)
    {
        var lado = final.LadoVencedor switch
        {
            LadoJogo.Mandante => final.Resumo.Mandante,
            LadoJogo.Visitante => final.Resumo.Visitante,
            _ => null
        };

        return lado is { CodigoFifa: { } codigo }
            ? new CampeaoDto(lado.Nome, codigo, titulos.Anteriores(codigo) + 1)
            : null;
    }

    /// <summary>O jogo da fase; mais ou menos de um indica dados corrompidos e não é mascarado.</summary>
    private async Task<JogoMataMataDto> UnicoJogoAsync(Fase fase, CancellationToken cancellationToken)
    {
        var jogos = (await mataMata.ObterFaseAsync(fase, cancellationToken)).SelectMany(d => d.Jogos).ToList();
        return jogos.Count == 1
            ? jogos[0]
            : throw new InvalidOperationException($"Esperado exatamente um jogo na fase {fase}, encontrados {jogos.Count}.");
    }
}
