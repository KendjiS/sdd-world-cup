namespace PortalCopa26.Services;

/// <summary>
/// Serializa as gravações de resultados do mata-mata na aplicação inteira (Singleton): cada gravação lê o
/// chaveamento, aplica o resultado e limpa os dependentes; duas gravações simultâneas poderiam se sobrepor.
/// </summary>
public sealed class MataMataGravacaoLock : IDisposable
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
