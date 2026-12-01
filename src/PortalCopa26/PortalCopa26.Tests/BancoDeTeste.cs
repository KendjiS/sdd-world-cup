using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using PortalCopa26.Data;
using PortalCopa26.Data.Seed;
using PortalCopa26.Services;

namespace PortalCopa26.Tests;

/// <summary>
/// Banco SQLite em arquivo temporário, criado com o esquema do EF Core e populado pelo
/// <see cref="DatabaseSeeder"/> com os mesmos JSON oficiais da aplicação. Cada teste usa o seu.
/// </summary>
internal sealed class BancoDeTeste : IAsyncDisposable
{
    private readonly string _caminho;

    private BancoDeTeste(string caminho) => _caminho = caminho;

    public static async Task<BancoDeTeste> CriarAsync()
    {
        var banco = new BancoDeTeste(Path.Combine(Path.GetTempPath(), $"portalcopa-teste-{Guid.NewGuid():N}.db"));

        await using var contexto = banco.CriarContexto();
        await contexto.Database.EnsureCreatedAsync();
        await new DatabaseSeeder(NullLogger<DatabaseSeeder>.Instance).SeedAsync(contexto);

        return banco;
    }

    public PortalCopaDbContext CriarContexto() =>
        new(new DbContextOptionsBuilder<PortalCopaDbContext>().UseSqlite($"Data Source={_caminho}").Options);

    /// <summary>
    /// Novo serviço sobre o mesmo arquivo. Com um lock novo, equivale a reiniciar a aplicação;
    /// com o mesmo lock, equivale a duas abas do navegador na mesma instância.
    /// </summary>
    public SimuladorService CriarServico(SimulacaoGravacaoLock? gravacaoLock = null, TimeProvider? relogio = null) =>
        new(new FabricaDeContextos(this), gravacaoLock ?? new SimulacaoGravacaoLock(), relogio ?? TimeProvider.System);

    /// <summary>Leitura compartilhada da fase de grupos sobre o mesmo arquivo.</summary>
    public FaseGruposConsulta CriarFaseGrupos() => new(new FabricaDeContextos(this));

    /// <summary>Serviço de grupos (página Grupos) sobre o mesmo arquivo.</summary>
    public GrupoService CriarGrupos() => new(new FabricaDeContextos(this));

    /// <summary>Serviço de seleções (página Seleções) sobre o mesmo arquivo.</summary>
    public SelecaoService CriarSelecoes() => new(new FabricaDeContextos(this));

    /// <summary>Serviço do ranking FIFA (página Ranking) sobre o mesmo arquivo.</summary>
    public RankingFifaService CriarRanking() => new(new FabricaDeContextos(this));

    public ValueTask DisposeAsync()
    {
        SqliteConnection.ClearAllPools();

        foreach (var arquivo in new[] { _caminho, _caminho + "-wal", _caminho + "-shm" })
        {
            try
            {
                File.Delete(arquivo);
            }
            catch (IOException)
            {
                // Arquivo temporário em uso: o sistema operacional o recolhe depois.
            }
        }

        return ValueTask.CompletedTask;
    }

    private sealed class FabricaDeContextos(BancoDeTeste banco) : IDbContextFactory<PortalCopaDbContext>
    {
        public PortalCopaDbContext CreateDbContext() => banco.CriarContexto();

        public Task<PortalCopaDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(banco.CriarContexto());
    }
}

/// <summary>Relógio controlado pelo teste, para verificar <c>AtualizadaEmUtc</c>.</summary>
internal sealed class RelogioFixo(DateTimeOffset inicio) : TimeProvider
{
    private DateTimeOffset _agora = inicio;

    public override DateTimeOffset GetUtcNow() => _agora;

    public void Avancar(TimeSpan intervalo) => _agora = _agora.Add(intervalo);
}
