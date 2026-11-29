namespace PortalCopa26.Services;

/// <summary>
/// Serializa as gravações da simulação atual na aplicação inteira (registrado como Singleton),
/// para que gravações seguidas ou de abas diferentes não tentem inserir o mesmo resultado
/// ao mesmo tempo e violem o índice único de <c>SimulacaoJogos</c>.
/// </summary>
public sealed class SimulacaoGravacaoLock : IDisposable
{
    private readonly SemaphoreSlim _semaforo = new(1, 1);

    public async Task<IDisposable> AdquirirAsync(CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);
        return new Liberacao(_semaforo);
    }

    public void Dispose() => _semaforo.Dispose();

    private sealed class Liberacao(SemaphoreSlim semaforo) : IDisposable
    {
        private int _liberado;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _liberado, 1) == 0)
            {
                semaforo.Release();
            }
        }
    }
}
