
using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using FaEye.App.ViewModels;
using FaEye.Core.Eye;

namespace FaEye.App.Controls.Eye;

public partial class EyeControl : UserControl
{
    private EyeViewModel? _viewModel;

    private PixelPoint _clickPosition;
    private double _targetAngle;

    public EyeControl()
    {
        InitializeComponent();

        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnPropertyChanged;
            _viewModel.ClickRotationRequested -= OnClickRotationRequested;
        }

        _viewModel = DataContext as EyeViewModel;

        if (_viewModel is null)
            return;

        _viewModel.PropertyChanged += OnPropertyChanged;
        _viewModel.ClickRotationRequested += OnClickRotationRequested;

        ConfigureRotation(_viewModel.Settings.AnimationDuration);

        UpdateAppearance(_viewModel.State);
    }

    private void OnPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EyeViewModel.State)
            && _viewModel is not null)

        {
            UpdateAppearance(_viewModel.State);
        }

        Console.WriteLine($"[{DateTime.Now}] Status: {_viewModel?.State}");
    }

    private void UpdateAppearance(EyeState state)
    {
        if (_viewModel is null)
            return;

        var settings = _viewModel.Settings;
        bool dimmed = state == EyeState.Dimmed;

        EyeDim.Width = dimmed
            ? settings.DimSize
            : settings.Size;

        EyeDim.Height = dimmed
            ? settings.DimSize
            : settings.Size;

        EyeDim.Opacity = dimmed
            ? settings.DimOpacity
            : settings.Opacity;

        EyeImage.IsVisible = !dimmed;
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
        => _viewModel?.OnPointerEntered();

    private void OnPointerExited(object? sender, PointerEventArgs e)
        => _viewModel?.OnPointerExited();

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        if (TopLevel.GetTopLevel(this) is not Window window)
            return;

        _clickPosition = GetMousePosition(e);

        _viewModel?.BeginDragging();

        window.BeginMoveDrag(e);
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _viewModel?.EndDragging();

        if (IsClick(GetMousePosition(e)))
            _viewModel?.OnClick();
    }

    private void OnClickRotationRequested(double angle)
    {
        Dispatcher.UIThread.Post(() =>
        {
            _targetAngle += angle;

            EyeImage.RenderTransform =
                TransformOperations.Parse($"rotate({_targetAngle}deg)");
        });
    }

    private bool IsClick(PixelPoint releasePosition)
        => Math.Abs(releasePosition.X - _clickPosition.X) <= 5
        && Math.Abs(releasePosition.Y - _clickPosition.Y) <= 5;

    private PixelPoint GetMousePosition(PointerEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var position = e.GetPosition(topLevel);
        return topLevel!.PointToScreen(position);
    }

    private void ConfigureRotation(double duration)
    {
        EyeImage.Transitions = new Transitions
        {
            new TransformOperationsTransition
            {
                Property = Visual.RenderTransformProperty,
                Duration = TimeSpan.FromMilliseconds(duration)
            }
        };
    }
}