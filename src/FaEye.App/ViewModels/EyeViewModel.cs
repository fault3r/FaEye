
using System;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using FaEye.Application.Eye;
using FaEye.Core.Eye;

namespace FaEye.App.ViewModels;

public partial class EyeViewModel : ViewModelBase, IDisposable
{
    private readonly EyeController _controller;

    [ObservableProperty]
    private EyeState state = EyeState.Visible;

    public EyeViewModel(EyeSettings settings)
    {
        _controller = new EyeController(settings);
        _controller.StateChanged += HandleStateChanged;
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
        _controller.Show();
    }

    public void OnPointerExited()
    {
        _controller.StartDimTimer();
    }

    public void BeginDragging()
    {
        _controller.BeginDragging();
    }

    public void EndDragging()
    {
        _controller.EndDragging();
    }

    public void Dispose()
    {
        _controller.StateChanged -= HandleStateChanged;
        _controller.Dispose();
    }
}
