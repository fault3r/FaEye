
using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Threading;
using FaEye.App.Controls.Eye;
using FaEye.Core.Eye;

namespace FaEye.App.Controls.Eye;

public partial class EyeControl : UserControl
{
    private EyeViewModel? _viewModel;
    private double _rotationAngle;

    public EyeControl()
    {
        InitializeComponent();

        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
            _viewModel.RotationRequested -= OnRotationRequested;
        }

        _viewModel = DataContext as EyeViewModel;

        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
            _viewModel.RotationRequested += OnRotationRequested;

            ConfigureRotation(_viewModel.Settings.ClickRotationDuration);

            UpdateAppearance(_viewModel.State);
        }
    }

    private void OnRotationRequested(double angle)
    {
        Dispatcher.UIThread.Post(() =>
        {
            _rotationAngle += angle;

            EyeImage.RenderTransform =
                TransformOperations.Parse($"rotate({_rotationAngle}deg)");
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

    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EyeViewModel.State) &&
            _viewModel is not null)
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

        CircleBorder.Width = dimmed
            ? settings.DimSize
            : settings.Size;

        CircleBorder.Height = dimmed
            ? settings.DimSize
            : settings.Size;

        EyeImage.IsVisible = !dimmed;

        CircleBorder.Opacity = dimmed
            ? settings.DimOpacity
            : settings.Opacity;
    }

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        _viewModel?.OnPointerEntered();
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        _viewModel?.OnPointerExited();
    }

    private void OnPointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        _viewModel?.OnClick();
        _viewModel?.BeginDragging();

        var window = TopLevel.GetTopLevel(this) as Window;
        window?.BeginMoveDrag(e);
    }

    private void OnPointerReleased(
        object? sender,
        PointerReleasedEventArgs e)
    {
        _viewModel?.EndDragging();
    }

    protected override void OnDetachedFromVisualTree(
        Avalonia.VisualTreeAttachmentEventArgs e)
    {
        if (_viewModel is not null)
        {
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
            _viewModel.RotationRequested -= OnRotationRequested;
        }

        base.OnDetachedFromVisualTree(e);
    }
}
