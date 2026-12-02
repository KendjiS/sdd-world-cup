using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using PortalCopa26.Models;

namespace PortalCopa26.Data.Seed;

/// <summary>
/// Carga inicial idempotente dos dados oficiais da Copa 2026 a partir de
/// <c>Data/Seed/*.json</c> (gerados por <c>tools/seed-generator</c>).
/// Cada tabela só é carregada se estiver vazia. Simulações nunca são tocadas.
/// A única exceção é o complemento de elencos (<see cref="CompletarElencosAsync"/>), que roda
/// em todo início e só insere complementos ausentes ou remove jogadores gerados.
/// </summary>
public class DatabaseSeeder(ILogger<DatabaseSeeder> logger, string? seedDirectory = null)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Pasta dos JSON de seed; por padrão, <c>Data/Seed</c> ao lado da aplicação (outra pasta só em testes).</summary>
    private readonly string _seedDirectory = seedDirectory ?? Path.Combine(AppContext.BaseDirectory, "Data", "Seed");

    public async Task SeedAsync(PortalCopaDbContext context, CancellationToken cancellationToken = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        var carregadas = 0;
        carregadas += await SeedTableAsync(context.Grupos, "grupos.json", SeedGruposAsync, context, cancellationToken);
        carregadas += await SeedTableAsync(context.Selecoes, "selecoes.json", SeedSelecoesAsync, context, cancellationToken);
        carregadas += await SeedTableAsync(context.Estadios, "estadios.json", SeedEstadiosAsync, context, cancellationToken);
        var jogos = await LerAsync<JogoSeed>("jogos.json", cancellationToken);
        carregadas += await SeedTableAsync(context.Jogos, "jogos.json", (c, _, ct) => SeedJogosAsync(c, jogos, ct), context, cancellationToken);
        carregadas += await SeedJogosSegundaFase(context, jogos, cancellationToken);
        carregadas += await SeedJogosOitavas(context, jogos, cancellationToken);
        carregadas += await SeedJogosFasesFinaisAsync(context, jogos, cancellationToken);
        carregadas += await VincularOrigensAsync(context, jogos, Fase.Quartas, "Quartas", cancellationToken);
        carregadas += await VincularOrigensAsync(context, jogos, Fase.Semifinal, "Semifinais", cancellationToken);
        carregadas += await VincularOrigensAsync(context, jogos, Fase.TerceiroLugar, "Terceiro lugar", cancellationToken);
        carregadas += await VincularOrigensAsync(context, jogos, Fase.Final, "Final", cancellationToken);
        carregadas += await SeedTableAsync(context.Jogadores, "jogadores.json", SeedJogadoresAsync, context, cancellationToken);
        carregadas += await SeedTableAsync(context.RankingFifa, "ranking.json", SeedRankingAsync, context, cancellationToken);
        carregadas += await CompletarElencosAsync(context, "jogadores_complementares.json", cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        if (carregadas == 0)
        {
            logger.LogInformation(
                "Seed já aplicado: todas as tabelas de dados oficiais já estavam populadas e os elencos já estavam completos.");
        }
    }

    /// <summary>
    /// Completa os elencos incompletos nas fontes (roda em todo início, inclusive com
    /// <c>Jogadores</c> já populada). Para cada seleção do arquivo de complementos ou com
    /// jogadores gerados no banco: (1) insere os complementos oficiais ausentes por nome
    /// exato; (2) remove os gerados se os oficiais somarem 26 ou mais; (3) senão, insere
    /// os gerados ausentes até 26. Nunca altera nem remove jogadores oficiais.
    /// </summary>
    /// <returns>1 se algum jogador foi inserido ou removido; 0 caso contrário.</returns>
    private async Task<int> CompletarElencosAsync(PortalCopaDbContext context, string arquivo, CancellationToken ct)
    {
        const int elencoMinimo = 26;

        var complementos = (await LerAsync<JogadorSeed>(arquivo, ct)).ToLookup(c => c.Selecao);
        var selecoes = await context.Selecoes.ToDictionaryAsync(s => s.CodigoFifa, s => s.Id, ct);
        var comGerados = await context.Jogadores
            .Where(j => j.Gerado)
            .Select(j => j.Selecao!.CodigoFifa)
            .Distinct()
            .ToListAsync(ct);

        var inseridos = 0;
        var removidos = 0;

        foreach (var codigo in complementos.Select(g => g.Key).Union(comGerados).Order(StringComparer.Ordinal))
        {
            var selecaoId = Resolver(selecoes, codigo, "seleção");
            var elenco = await context.Jogadores.Where(j => j.SelecaoId == selecaoId).ToListAsync(ct);
            var nomes = elenco.Select(j => j.Nome).ToHashSet(StringComparer.Ordinal);

            // 1. Complementos oficiais ausentes.
            foreach (var oficial in complementos[codigo].Where(c => !c.Gerado && !nomes.Contains(c.Nome)))
            {
                var jogador = NovoJogador(oficial, selecaoId);
                context.Jogadores.Add(jogador);
                elenco.Add(jogador);
                nomes.Add(oficial.Nome);
                inseridos++;
            }

            // 2. Com 26 ou mais oficiais, a seleção não tem gerados.
            var gerados = elenco.Where(j => j.Gerado).ToList();
            if (elenco.Count - gerados.Count >= elencoMinimo)
            {
                context.Jogadores.RemoveRange(gerados);
                removidos += gerados.Count;
                continue;
            }

            // 3. Gerados ausentes, só até 26.
            foreach (var gerado in complementos[codigo].Where(c => c.Gerado && !nomes.Contains(c.Nome)))
            {
                if (elenco.Count >= elencoMinimo)
                {
                    break;
                }

                var jogador = NovoJogador(gerado, selecaoId);
                context.Jogadores.Add(jogador);
                elenco.Add(jogador);
                nomes.Add(gerado.Nome);
                inseridos++;
            }
        }

        await context.SaveChangesAsync(ct);
        context.ChangeTracker.Clear();

        if (inseridos == 0 && removidos == 0)
        {
            logger.LogInformation("Seed complemento de elencos: elencos já completos, nada alterado.");
            return 0;
        }

        logger.LogInformation(
            "Seed complemento de elencos: {Inseridos} jogadores inseridos e {Removidos} gerados removidos.",
            inseridos, removidos);
        return 1;
    }

    private static Jogador NovoJogador(JogadorSeed d, int selecaoId) => new()
    {
        Nome = d.Nome,
        Posicao = d.Posicao,
        Idade = d.Idade,
        Gols = d.Gols,
        ParticipacoesCopas = d.ParticipacoesCopas,
        Gerado = d.Gerado,
        SelecaoId = selecaoId
    };

    private async Task<int> SeedTableAsync<TEntity>(
        DbSet<TEntity> set,
        string arquivo,
        Func<PortalCopaDbContext, string, CancellationToken, Task<int>> seed,
        PortalCopaDbContext context,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        var tabela = context.Model.FindEntityType(typeof(TEntity))?.GetTableName() ?? typeof(TEntity).Name;

        if (await set.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Seed {Tabela}: já populada, ignorada.", tabela);
            return 0;
        }

        var total = await seed(context, arquivo, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        context.ChangeTracker.Clear();

        logger.LogInformation("Seed {Tabela}: {Total} registros carregados.", tabela, total);
        return 1;
    }

    private async Task<int> SeedGruposAsync(PortalCopaDbContext context, string arquivo, CancellationToken ct)
    {
        var dados = await LerAsync<GrupoSeed>(arquivo, ct);
        context.Grupos.AddRange(dados.Select(d => new Grupo { Codigo = d.Codigo }));
        return dados.Count;
    }

    private async Task<int> SeedSelecoesAsync(PortalCopaDbContext context, string arquivo, CancellationToken ct)
    {
        var dados = await LerAsync<SelecaoSeed>(arquivo, ct);
        var grupos = await context.Grupos.ToDictionaryAsync(g => g.Codigo, g => g.Id, ct);

        context.Selecoes.AddRange(dados.Select(d => new Selecao
        {
            CodigoFifa = d.CodigoFifa,
            Nome = d.Nome,
            Tecnico = d.Tecnico,
            CabecaDeChave = d.CabecaDeChave,
            GrupoId = Resolver(grupos, d.Grupo, "grupo")
        }));
        return dados.Count;
    }

    private async Task<int> SeedEstadiosAsync(PortalCopaDbContext context, string arquivo, CancellationToken ct)
    {
        var dados = await LerAsync<EstadioSeed>(arquivo, ct);
        context.Estadios.AddRange(dados.Select(d => new Estadio
        {
            Nome = d.Nome,
            Cidade = d.Cidade,
            Pais = d.Pais,
            Capacidade = d.Capacidade
        }));
        return dados.Count;
    }

    /// <summary>Jogos da fase de grupos (só com a tabela Jogos vazia). O mata-mata tem etapas próprias.</summary>
    private static async Task<int> SeedJogosAsync(PortalCopaDbContext context, IReadOnlyList<JogoSeed> jogos, CancellationToken ct)
    {
        var dados = jogos.Where(j => j.Fase == Fase.Grupos).OrderBy(j => j.Numero).ToList();
        var mapas = await MapasJogoAsync(context, ct);
        context.Jogos.AddRange(dados.Select(d => NovoJogo(d, mapas)));
        return dados.Count;
    }

    /// <summary>
    /// Garante os 16 jogos da Segunda Fase (fonte: copa2026_Jogos_Segunda_fase.txt, via jogos.json).
    /// Roda em todo início: insere os ausentes por número e nunca altera os existentes.
    /// </summary>
    /// <returns>1 se algum jogo foi inserido; 0 caso contrário.</returns>
    private Task<int> SeedJogosSegundaFase(PortalCopaDbContext context, IReadOnlyList<JogoSeed> jogos, CancellationToken ct) =>
        InserirJogosAusentesAsync(context, jogos, [Fase.SegundaFase], "Segunda Fase", ct);

    /// <summary>
    /// Garante os 8 jogos das Oitavas (fonte: copa2026_jogos_oitavas.txt, via jogos.json) e grava, nas vagas
    /// ainda sem vínculo, a referência ao jogo de origem. Nenhuma seleção é gravada nas Oitavas.
    /// </summary>
    /// <returns>1 se algum jogo foi inserido ou vinculado; 0 caso contrário.</returns>
    private async Task<int> SeedJogosOitavas(PortalCopaDbContext context, IReadOnlyList<JogoSeed> jogos, CancellationToken ct)
    {
        var inseridos = await InserirJogosAusentesAsync(context, jogos, [Fase.Oitavas], "Oitavas", ct);
        var vinculados = await VincularOrigensAsync(context, jogos, Fase.Oitavas, "Oitavas", ct);

        return inseridos == 1 || vinculados == 1 ? 1 : 0;
    }

    /// <summary>
    /// Grava, nas vagas ainda sem vínculo dos jogos da <paramref name="fase"/>, a referência ao jogo de origem
    /// indicada nas fontes (via jogos.json). Vagas já vinculadas não são tocadas, nem seleções ou placares.
    /// Um rótulo de origem inexistente interrompe a carga.
    /// </summary>
    /// <returns>1 se alguma vaga foi vinculada; 0 caso contrário.</returns>
    private async Task<int> VincularOrigensAsync(
        PortalCopaDbContext context, IReadOnlyList<JogoSeed> jogos, Fase fase, string descricao, CancellationToken ct)
    {
        var idPorRotulo = await context.Jogos
            .Where(j => j.Rotulo != null)
            .ToDictionaryAsync(j => j.Rotulo!, j => j.Id, ct);
        var dadosPorNumero = jogos.Where(j => j.Fase == fase).ToDictionary(j => j.Numero);
        var jogosDaFase = await context.Jogos.Where(j => j.Fase == fase).ToListAsync(ct);

        var vinculados = 0;
        foreach (var jogo in jogosDaFase)
        {
            var dados = dadosPorNumero[jogo.Numero];
            if (jogo.JogoOrigemMandanteId is null && dados.OrigemMandante is { } origemM)
            {
                jogo.JogoOrigemMandanteId = Resolver(idPorRotulo, origemM.Rotulo, "jogo de origem");
                jogo.TipoVagaMandante = origemM.Tipo;
                vinculados++;
            }

            if (jogo.JogoOrigemVisitanteId is null && dados.OrigemVisitante is { } origemV)
            {
                jogo.JogoOrigemVisitanteId = Resolver(idPorRotulo, origemV.Rotulo, "jogo de origem");
                jogo.TipoVagaVisitante = origemV.Tipo;
                vinculados++;
            }
        }

        await context.SaveChangesAsync(ct);
        context.ChangeTracker.Clear();

        if (vinculados == 0)
        {
            logger.LogInformation("Seed vínculos ({Descricao}): já gravados, nada alterado.", descricao);
        }
        else
        {
            logger.LogInformation(
                "Seed vínculos ({Descricao}): {Vinculados} vagas vinculadas aos jogos de origem.", descricao, vinculados);
        }

        return vinculados > 0 ? 1 : 0;
    }

    /// <summary>
    /// Quartas, semifinais, 3º lugar e final ausentes, inseridos sem vínculos de origem. Os vínculos de todas essas
    /// fases (vencedores; no 3º lugar, perdedores das Semifinais) são gravados em seguida por <see cref="VincularOrigensAsync"/>.
    /// </summary>
    private Task<int> SeedJogosFasesFinaisAsync(PortalCopaDbContext context, IReadOnlyList<JogoSeed> jogos, CancellationToken ct) =>
        InserirJogosAusentesAsync(context, jogos, [Fase.Quartas, Fase.Semifinal, Fase.TerceiroLugar, Fase.Final], "fases finais", ct);

    /// <summary>
    /// Insere, em ordem de número, os jogos das <paramref name="fases"/> ausentes no banco. Um número já
    /// existente com outra fase ou outro rótulo indica banco inconsistente com as fontes e interrompe a carga.
    /// </summary>
    private async Task<int> InserirJogosAusentesAsync(
        PortalCopaDbContext context, IReadOnlyList<JogoSeed> jogos, Fase[] fases, string descricao, CancellationToken ct)
    {
        var dados = jogos.Where(j => fases.Contains(j.Fase)).OrderBy(j => j.Numero).ToList();
        var numeros = dados.Select(d => d.Numero).ToList();
        var existentes = await context.Jogos
            .Where(j => numeros.Contains(j.Numero))
            .Select(j => new { j.Numero, j.Fase, j.Rotulo })
            .ToDictionaryAsync(j => j.Numero, ct);

        foreach (var d in dados.Where(d => existentes.ContainsKey(d.Numero)))
        {
            var atual = existentes[d.Numero];
            if (atual.Fase != d.Fase || atual.Rotulo != d.Rotulo)
            {
                throw new InvalidOperationException(
                    $"Seed: o jogo {d.Numero} no banco é '{atual.Rotulo}' ({atual.Fase}), mas nas fontes é '{d.Rotulo}' ({d.Fase}).");
            }
        }

        var ausentes = dados.Where(d => !existentes.ContainsKey(d.Numero)).ToList();
        if (ausentes.Count == 0)
        {
            logger.LogInformation("Seed jogos {Descricao}: já carregados, nada alterado.", descricao);
            return 0;
        }

        var mapas = await MapasJogoAsync(context, ct);
        context.Jogos.AddRange(ausentes.Select(d => NovoJogo(d, mapas)));
        await context.SaveChangesAsync(ct);
        context.ChangeTracker.Clear();

        logger.LogInformation("Seed jogos {Descricao}: {Total} jogos inseridos.", descricao, ausentes.Count);
        return 1;
    }

    private static async Task<MapasJogo> MapasJogoAsync(PortalCopaDbContext context, CancellationToken ct) => new(
        await context.Grupos.ToDictionaryAsync(g => g.Codigo, g => g.Id, ct),
        await context.Selecoes.ToDictionaryAsync(s => s.CodigoFifa, s => s.Id, ct),
        await context.Estadios.ToDictionaryAsync(e => e.Cidade, e => e.Id, ct));

    /// <summary>Jogo a partir do seed, sem vínculos de origem (gravados por <see cref="VincularOrigensAsync"/>).</summary>
    private static Jogo NovoJogo(JogoSeed d, MapasJogo mapas) => new()
    {
        Numero = d.Numero,
        Fase = d.Fase,
        Rotulo = d.Rotulo,
        DataHoraUtc = d.DataHoraUtc.UtcDateTime,
        GrupoId = d.Grupo is null ? null : Resolver(mapas.Grupos, d.Grupo, "grupo"),
        EstadioId = Resolver(mapas.Estadios, d.CidadeEstadio, "estádio"),
        SelecaoMandanteId = d.Mandante is null ? null : Resolver(mapas.Selecoes, d.Mandante, "seleção"),
        SelecaoVisitanteId = d.Visitante is null ? null : Resolver(mapas.Selecoes, d.Visitante, "seleção"),
        DescricaoMandante = d.DescricaoMandante,
        DescricaoVisitante = d.DescricaoVisitante
    };

    private async Task<int> SeedJogadoresAsync(PortalCopaDbContext context, string arquivo, CancellationToken ct)
    {
        var dados = await LerAsync<JogadorSeed>(arquivo, ct);
        var selecoes = await context.Selecoes.ToDictionaryAsync(s => s.CodigoFifa, s => s.Id, ct);

        context.Jogadores.AddRange(dados.Select(d => NovoJogador(d, Resolver(selecoes, d.Selecao, "seleção"))));
        return dados.Count;
    }

    private async Task<int> SeedRankingAsync(PortalCopaDbContext context, string arquivo, CancellationToken ct)
    {
        var dados = await LerAsync<RankingSeed>(arquivo, ct);
        var selecoes = await context.Selecoes.ToDictionaryAsync(s => s.CodigoFifa, s => s.Id, ct);

        context.RankingFifa.AddRange(dados.Select(d => new RankingFifa
        {
            Posicao = d.Posicao,
            NomeSelecao = d.NomeSelecao,
            Pontos = d.Pontos,
            SelecaoId = d.Selecao is null ? null : Resolver(selecoes, d.Selecao, "seleção")
        }));
        return dados.Count;
    }

    private async Task<List<T>> LerAsync<T>(string arquivo, CancellationToken ct)
    {
        var caminho = Path.Combine(_seedDirectory, arquivo);
        await using var stream = File.OpenRead(caminho);
        return await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions, ct)
            ?? throw new InvalidOperationException($"Arquivo de seed vazio ou inválido: {caminho}");
    }

    private static int Resolver(Dictionary<string, int> mapa, string chave, string tipo) =>
        mapa.TryGetValue(chave, out var id)
            ? id
            : throw new InvalidOperationException($"Seed: {tipo} '{chave}' não encontrado.");

    private sealed record GrupoSeed(string Codigo);

    private sealed record SelecaoSeed(string CodigoFifa, string Nome, string Tecnico, string Grupo, bool CabecaDeChave);

    private sealed record EstadioSeed(string Nome, string Cidade, PaisSede Pais, int Capacidade);

    private sealed record JogoSeed(
        int Numero,
        Fase Fase,
        string? Rotulo,
        string? Grupo,
        string CidadeEstadio,
        DateTimeOffset DataHoraUtc,
        string? Mandante,
        string? Visitante,
        string? DescricaoMandante,
        string? DescricaoVisitante,
        OrigemSeed? OrigemMandante = null,
        OrigemSeed? OrigemVisitante = null);

    /// <summary>Vaga definida por outro jogo: rótulo do jogo de origem e tipo (vencedor ou perdedor).</summary>
    private sealed record OrigemSeed(string Rotulo, TipoVaga Tipo);

    private sealed record MapasJogo(
        Dictionary<string, int> Grupos,
        Dictionary<string, int> Selecoes,
        Dictionary<string, int> Estadios);

    /// <summary>Jogador de <c>jogadores.json</c> ou de <c>jogadores_complementares.json</c>.</summary>
    private sealed record JogadorSeed(
        string Selecao,
        string Nome,
        Posicao Posicao,
        int? Idade,
        int? Gols,
        int ParticipacoesCopas,
        bool Gerado = false);

    private sealed record RankingSeed(int Posicao, string NomeSelecao, decimal Pontos, string? Selecao);
}
