namespace Rango.Business.Settings;

/// <summary>
/// O RangoContext é único na aplicação (singleton) e o DbContext não aceita duas operações ao mesmo tempo.
/// Os serviços entram por aqui antes de acessar o banco, então telas que carregam juntas (ou cliques
/// rápidos) ficam em fila em vez de gerar "A second operation was started on this context instance".
/// </summary>
public static class DbGate
{
    private static readonly SemaphoreSlim Semaphore = new(1, 1);

    public static async Task<IDisposable> EnterAsync()
    {
        await Semaphore.WaitAsync();
        return new Releaser();
    }

    private sealed class Releaser : IDisposable
    {
        private int _disposed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
                Semaphore.Release();
        }
    }
}
