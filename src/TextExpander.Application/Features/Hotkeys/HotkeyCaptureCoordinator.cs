namespace TextExpander.Application.Features.Hotkeys;

/// <summary>Call on the UI context. Notifications remain suppressed through pause, dialog and
/// restoration, including cancellation or a failed pause. No settings are persisted here.</summary>
public sealed class HotkeyCaptureCoordinator
{
    private volatile bool _active;
    public bool IsActive => _active;

    /// <param name="restorePending">Optional. Returns the next catalog restoration, or null when the
    /// latest catalog is applied. The null check and deactivation run without yielding, so a reload
    /// is either restored here or arrives after suppression ends and applies itself.</param>
    public async Task<T> RunAsync<T>(Func<Task> pause, Func<Task> restore, Func<Task<T>> capture,
        Func<Task?>? restorePending = null)
    {
        if (IsActive) throw new InvalidOperationException("Acquisizione hotkey già in corso.");
        _active = true;
        try
        {
            await pause();
            return await capture();
        }
        finally
        {
            try
            {
                await restore();
                while (restorePending?.Invoke() is { } pending) await pending;
            }
            finally { _active = false; }
        }
    }
}
