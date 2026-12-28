
using System;
using System.Threading;
using System.Threading.Tasks;
using FaEye.Core.Eye;

namespace FaEye.Application.Eye;

public sealed class EyeApplication : IDisposable
{
    public EyeState State { get; private set; }

    private readonly EyeSettings _settings;

    private CancellationTokenSource? dim;
    private bool disposed;

    public EyeApplication(EyeSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _settings = settings;

        State = EyeState.Visible;
    }

    public event Action<EyeState>? StateChanged;
    public event Action<double>? RotationRequested;

    private void SetState(EyeState state)
    {
        if (State == state)
            return;

        State = state;
        StateChanged?.Invoke(State);
    }

    public void Show()
    {
        ThrowIfDisposed();

        CancelDimTimer();

        SetState(EyeState.Visible);
    }

    public void Dim()
    {
        ThrowIfDisposed();

        CancelDimTimer();

        if (State == EyeState.Dragging)
            return;

        SetState(EyeState.Dimmed);
    }

    public void BeginDragging()
    {
        ThrowIfDisposed();

        CancelDimTimer();

        SetState(EyeState.Dragging);
    }

    public void EndDragging()
    {
        ThrowIfDisposed();

        SetState(EyeState.Visible);

        StartDimTimer();
    }

    public void StartDimTimer()
    {
        ThrowIfDisposed();

        CancelDimTimer();

        if (State == EyeState.Dragging)
            return;

        var cancellation = new CancellationTokenSource();
        dim = cancellation;

        _ = DimAfterDelayAsync(cancellation);
    }

    public void CancelDimTimer()
    {
        var cancellation = dim;
        dim = null;

        cancellation?.Cancel();
    }

    private async Task DimAfterDelayAsync(
        CancellationTokenSource cancellation)
    {
        try
        {
            await Task.Delay(
                TimeSpan.FromSeconds(_settings.DimDelay),
                cancellation.Token
            );

            if (!disposed
                && !cancellation.IsCancellationRequested
                && State != EyeState.Dragging)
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
            if (ReferenceEquals(dim, cancellation))
                dim = null;

            cancellation.Dispose();
        }
    }

    public void Click()
    {
        ThrowIfDisposed();

        RotationRequested?.Invoke(
            _settings.ClickRotationAngle);
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        CancelDimTimer();
        StateChanged = null;
        RotationRequested = null;
    }

    private void ThrowIfDisposed()
        => ObjectDisposedException.ThrowIf(disposed, this);
}
