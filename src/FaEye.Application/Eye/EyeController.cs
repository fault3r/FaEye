
using System;
using System.Threading;
using System.Threading.Tasks;
using FaEye.Core.Eye;

namespace FaEye.Application.Eye;

public sealed class EyeController(EyeSettings settings) : IDisposable
{
    private readonly EyeSettings _settings = settings
            ?? throw new ArgumentNullException(nameof(settings));

    private CancellationTokenSource? _dimCancellation;
    private bool _disposed;

    public EyeState State { get; private set; } = EyeState.Visible;

    public event Action<EyeState>? StateChanged;

    //Normal visible state; cancels timer
    public void Show()
    {
        ThrowIfDisposed();

        CancelDimTimer();
        SetState(EyeState.Visible);
    }

    //Immediately dims the Eye
    public void Dim()
    {
        ThrowIfDisposed();

        CancelDimTimer();

        if (State != EyeState.Dragging)
            SetState(EyeState.Dimmed);
    }
    
    //Keeps Eye visible while dragging
    public void BeginDragging()
    {
        ThrowIfDisposed();

        CancelDimTimer();
        SetState(EyeState.Dragging);
    }

    //Returns to visible and starts timer
    public void EndDragging()
    {
        ThrowIfDisposed();

        SetState(EyeState.Visible);
        StartDimTimer();
    }

    //Starts or restarts dim delay
    public void StartDimTimer()
    {
        ThrowIfDisposed();

        CancelDimTimer();

        if (State == EyeState.Dragging)
            return;

        var cancellation = new CancellationTokenSource();
        _dimCancellation = cancellation;

        _ = DimAfterDelayAsync(cancellation);
    }

    //Cancels pending dim
    public void CancelDimTimer()
    {
        var cancellation = _dimCancellation;
        _dimCancellation = null;

        if (cancellation is null)
            return;

        cancellation.Cancel();
        cancellation.Dispose();
    }

    //Releases controller resources
    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        CancelDimTimer();

        StateChanged = null;
    }

    private async Task DimAfterDelayAsync(CancellationTokenSource cancellation)
    {
        try
        {
            await Task.Delay(
                TimeSpan.FromSeconds(_settings.DimDelay),
                cancellation.Token);

            if (!_disposed && !cancellation.IsCancellationRequested &&
                State != EyeState.Dragging)
            {
                SetState(EyeState.Dimmed);
            }
        }
        catch (OperationCanceledException)
        {
            // The timer was cancelled.
        }
        finally
        {
            if (ReferenceEquals(_dimCancellation, cancellation))
            {
                _dimCancellation = null;
                cancellation.Dispose();
            }
        }
    }

    private void SetState(EyeState state)
    {
        if (State == state)
            return;

        State = state;
        StateChanged?.Invoke(State);
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}
