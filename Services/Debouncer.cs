namespace EventEase.Services;

/// <summary>
/// Waits until input has been quiet for <paramref name="delayMs"/> before running an action,
/// so fast typing in a search box triggers one filter pass instead of one per keystroke.
/// </summary>
public sealed class Debouncer(int delayMs = 250) : IDisposable
{
    private CancellationTokenSource? _cts;

    public async Task RunAsync(Func<Task> action)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            await Task.Delay(delayMs, token);
            await action();
        }
        catch (TaskCanceledException)
        {
            // A newer keystroke replaced this one; nothing to do.
        }
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
