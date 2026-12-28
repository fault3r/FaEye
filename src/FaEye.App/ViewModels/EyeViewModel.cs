
using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using FaEye.Application.Eye;
using FaEye.Core.Eye;

namespace FaEye.App.ViewModels;

public partial class EyeViewModel : ViewModelBase, IDisposable
{
    private readonly EyeApplication _eye;
    public EyeSettings Settings { get; }


    [ObservableProperty]
    private EyeState state = EyeState.Visible;

    public event Action<double, double>? RotationRequested;

    public EyeViewModel(EyeSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Settings = settings;

        _eye = new EyeApplication(settings);
        _eye.StateChanged += HandleStateChanged;

        _eye.RotationRequested += HandleRotationRequested;
    }

    private void HandleRotationRequested(double angle, double duration)
    {
        RotationRequested?.Invoke(angle, duration);
    }

    private void HandleStateChanged(EyeState state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            State = state;
        });
    }

    public void OnPointerEntered()
    {
        _eye.Show();
    }

    public void OnPointerExited()
    {
        _eye.StartDimTimer();
    }

    public void BeginDragging()
    {
        _eye.BeginDragging();
    }

    public void EndDragging()
    {
        _eye.EndDragging();
    }

    public void OnClick()
    {
        _eye.Click();
    }

    public void Dispose()
    {
        _eye.StateChanged -= HandleStateChanged;
        _eye.RotationRequested -= HandleRotationRequested;
        _eye.Dispose();
    }
}
