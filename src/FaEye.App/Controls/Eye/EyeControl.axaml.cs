
using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using FaEye.App.ViewModels;
using FaEye.Core.Eye;

namespace FaEye.App.Controls.Eye;

public partial class EyeControl : UserControl
{
    private EyeViewModel? _viewModel;

    private double _targetAngle;

    private Point _pressPosition;
    private bool _isPressed;

    private const double DragThreshold = 5;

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

    private void OnPointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        _pressPosition = e.GetPosition(this);
        _isPressed = true;

        _viewModel?.BeginDragging();
    }

    private void OnPointerMoved(
        object? sender,
        PointerEventArgs e)
    {
        if (!_isPressed)
            return;

        var currentPosition = e.GetPosition(this);

        var delta = currentPosition - _pressPosition;

        if (Math.Abs(delta.X) > DragThreshold ||
            Math.Abs(delta.Y) > DragThreshold)
        {
            // User is moving the window.
        }
    }

    private void OnPointerReleased(
        object? sender,
        PointerReleasedEventArgs e)
    {
        if (!_isPressed)
            return;

        _isPressed = false;

        var releasePosition = e.GetPosition(this);
        var delta = releasePosition - _pressPosition;

        bool moved =
            Math.Abs(delta.X) > DragThreshold ||
            Math.Abs(delta.Y) > DragThreshold;

        if (!moved)
            _viewModel?.OnClick();

        _viewModel?.EndDragging();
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
