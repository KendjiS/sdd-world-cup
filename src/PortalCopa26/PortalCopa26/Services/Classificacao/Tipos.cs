namespace PortalCopa26.Services.Classificacao;

/// <summary>Seleção participante da fase de grupos, com a posição no ranking FIFA quando houver.</summary>
public sealed record SelecaoClassificavel(int Id, string Nome, string CodigoFifa, int? PosicaoRanking);

/// <summary>
/// Partida com resultado completo entre duas seleções do mesmo grupo. O núcleo só recebe partidas
/// completas: quem decide se um resultado conta (placar completo, oficial ou simulado) é o chamador.
/// </summary>
public sealed record PartidaClassificavel(int SelecaoMandanteId, int SelecaoVisitanteId, int GolsMandante, int GolsVisitante);

/// <summary>Linha de uma tabela de classificação.</summary>
public sealed record LinhaClassificacao(
    int Posicao,
    SelecaoClassificavel Selecao,
    int Jogos,
    int Vitorias,
    int Empates,
    int Derrotas,
    int GolsPro,
    int GolsContra,
    int Pontos)
{
    public int Saldo => GolsPro - GolsContra;
}

/// <summary>Terceiro colocado de um grupo na ordem do ranking de terceiros.</summary>
public sealed record TerceiroColocado(int Posicao, string Grupo, LinhaClassificacao Linha, bool Wildcard);
