
using System;
using FaEye.Core.Eye;

namespace FaEye.Application.Eye;

public sealed class EyeApplication : IDisposable
{
    public EyeState State { get; private set; }

    private readonly EyeSettings _settings;
    public EyeSettings Settings => _settings;

    private CancellationTokenSource? _dimCancellation;

    private bool _disposed;

    public EyeApplication(EyeSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        _settings = settings;

        State = EyeState.Visible;
    }

    public event Action<EyeState>? StateChanged;

    public event Action<double>? ClickRotationRequested;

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

        CancelDim();

        SetState(EyeState.Visible);
    }

    public void Dim()
    {
        ThrowIfDisposed();

        CancelDim();

        if (State == EyeState.Dragging)
            return;

        SetState(EyeState.Dimmed);
    }

    public void Drag()
    {
        ThrowIfDisposed();

        CancelDim();

        SetState(EyeState.Dragging);
    }

    public void ScheduleDim()
    {
        ThrowIfDisposed();

        CancelDim();

        if (State == EyeState.Dragging)
            return;

        var cancellation = new CancellationTokenSource();
        _dimCancellation = cancellation;

        _ = DimDelayAsync(cancellation);
    }

    public void CancelDim()
    {
        var cancellation = _dimCancellation;
        _dimCancellation = null;

        cancellation?.Cancel();
    }

    public void Click()
    {
        ThrowIfDisposed();

        ClickRotationRequested?.Invoke(
            _settings.ClickRotationAngle);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        CancelDim();

        StateChanged = null;

        ClickRotationRequested = null;
    }

    private async Task DimDelayAsync(
        CancellationTokenSource cancellation)
    {
        try
        {
            await Task.Delay(
                TimeSpan.FromSeconds(_settings.DimDelay),
                cancellation.Token
            );

            if (!_disposed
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
            if (ReferenceEquals(_dimCancellation, cancellation))
                _dimCancellation = null;

            cancellation.Dispose();
        }
    }

    private void ThrowIfDisposed()
        => ObjectDisposedException.ThrowIf(_disposed, this);
}
