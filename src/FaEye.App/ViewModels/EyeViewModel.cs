
using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using FaEye.Application.Eye;
using FaEye.Core.Eye;

namespace FaEye.App.ViewModels;

public partial class EyeViewModel : ViewModelBase, IDisposable
{
    private readonly EyeApplication _eyeApplication;
    public EyeSettings Settings => _eyeApplication.Settings;

    [ObservableProperty]
    private EyeState state;

    public event Action<double>? RotationRequested;

    public EyeViewModel(EyeApplication eyeApplication)        
    {
        ArgumentNullException.ThrowIfNull(eyeApplication);

        _eyeApplication = eyeApplication;

        State = _eyeApplication.State;

        _eyeApplication.StateChanged += HandleStateChanged;
        _eyeApplication.ClickRotationRequested += HandleClickRotationRequested;
    }

    private void HandleStateChanged(EyeState state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            State = state;
        });
    }

    private void HandleClickRotationRequested(double angle)
    {
        RotationRequested?.Invoke(angle);
    }

    public void OnPointerEntered()
        => _eyeApplication.Show();

    public void OnPointerExited()
        => _eyeApplication.ScheduleDim();

    public void BeginDragging()
        => _eyeApplication.Drag();

    public void EndDragging()
        => _eyeApplication.Show();

    public void OnClick()
        => _eyeApplication.Click();

    public void Dispose()
    {
        _eyeApplication.StateChanged -= HandleStateChanged;
        _eyeApplication.ClickRotationRequested -= HandleClickRotationRequested;

        _eyeApplication.Dispose();
    }
}