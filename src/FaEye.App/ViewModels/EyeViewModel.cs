
using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using FaEye.Application.Eye;
using FaEye.Core.Eye;

namespace FaEye.App.ViewModels;

public partial class EyeViewModel : ViewModelBase, IDisposable
{
    private readonly EyeApplication _application;
    public EyeSettings Settings => _application.Settings;

    [ObservableProperty]
    private EyeState state;

    public event Action<double>? ClickRotationRequested;

    public EyeViewModel(EyeApplication application)
    {
        ArgumentNullException.ThrowIfNull(application);

        _application = application;

        State = _application.State;

        _application.StateChanged += HandleStateChanged;
        _application.ClickRotationRequested += HandleClickRotationRequested;
    }
    
    private void HandleStateChanged(EyeState state)
    {
        Dispatcher.UIThread.Post(() =>
        {
            State = state;
        });
    }

    public void OnPointerEntered()
        => _application.Show();

    public void OnPointerExited()
        => _application.ScheduleDim();

    public void BeginDragging()
        => _application.Drag();

    public void EndDragging()
        => _application.Show();

    public void OnClick()
        => _application.Click();

    private void HandleClickRotationRequested(double angle)
    {
        ClickRotationRequested?.Invoke(angle);
    }

    public void Dispose()
    {
        _application.StateChanged -= HandleStateChanged;
        _application.ClickRotationRequested -= HandleClickRotationRequested;

        _application.Dispose();
    }
}