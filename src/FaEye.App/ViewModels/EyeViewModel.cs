
using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using FaEye.Application.Eye;
using FaEye.Core.Eye;

namespace FaEye.App.ViewModels;

public partial class EyeViewModel : ViewModelBase, IDisposable
{
    private readonly EyeApplication _eyeApplication;

    public EyeSettings Settings { get; }

    [ObservableProperty]
    private EyeState state;

    public event Action<double>? RotationRequested;

    public EyeViewModel(
        EyeApplication eyeApplication,
        EyeSettings settings)
    {
        ArgumentNullException.ThrowIfNull(eyeApplication);
        ArgumentNullException.ThrowIfNull(settings);

        _eyeApplication = eyeApplication;
        Settings = settings;

        State = _eyeApplication.State;

        _eyeApplication.StateChanged += HandleStateChanged;
        _eyeApplication.RotationRequested += HandleRotationRequested;
    }

    private void HandleStateChanged(EyeState state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            State = state;
        });
    }

    private void HandleRotationRequested(double angle)
    {
        RotationRequested?.Invoke(angle);
    }

    public void OnPointerEntered()
        => _eyeApplication.Show();

    public void OnPointerExited()
        => _eyeApplication.StartDimTimer();

    public void BeginDragging()
        => _eyeApplication.BeginDragging();

    public void EndDragging()
        => _eyeApplication.EndDragging();

    public void OnClick()
        => _eyeApplication.Click();

    public void Dispose()
    {
        _eyeApplication.StateChanged -= HandleStateChanged;
        _eyeApplication.RotationRequested -= HandleRotationRequested;

        _eyeApplication.Dispose();
    }
}