
using System;
using System.Threading;
using System.Threading.Tasks;
using FaEye.Core.Eye;

namespace FaEye.Application.Eye;

public sealed class EyeApplication : IDisposable
{
    public EyeState State { get; private set; }

    private EyeSettings _settings;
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
        ThrowIf_disposed();

        CancelDimTimer();

        SetState(EyeState.Visible);
    }

    public void Dim()
    {
        ThrowIf_disposed();

        CancelDimTimer();

        if (State == EyeState.Dragging)
            return;

        SetState(EyeState.Dimmed);
    }

    public void BeginDragging()
    {
        ThrowIf_disposed();

        CancelDimTimer();

        SetState(EyeState.Dragging);
    }

    public void EndDragging()
    {
        ThrowIf_disposed();

        SetState(EyeState.Visible);

        StartDimTimer();
    }

    public void StartDimTimer()
    {
        ThrowIf_disposed();

        CancelDimTimer();

        if (State == EyeState.Dragging)
            return;

        var cancellation = new CancellationTokenSource();
        _dimCancellation = cancellation;

        _ = DimAfterDelayAsync(cancellation);
    }

    public void CancelDimTimer()
    {
        var cancellation = _dimCancellation;
        _dimCancellation = null;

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

    public void Click()
    {
        ThrowIf_disposed();

        if (State == EyeState.Dragging)
            return;

        RotationRequested?.Invoke(
            _settings.ClickRotationAngle);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        CancelDimTimer();
        StateChanged = null;
        RotationRequested = null;
    }

    private void ThrowIf_disposed()
        => ObjectDisposedException.ThrowIf(_disposed, this);
}
