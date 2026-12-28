
using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using FaEye.App.ViewModels;
using FaEye.Core.Eye;

namespace FaEye.App.Controls.Eye;

public partial class EyeControl : UserControl
{
    private EyeViewModel? _viewModel;

    public EyeControl()
    {
        InitializeComponent();

        DataContextChanged += (_, _) =>
        {
            _viewModel = DataContext as EyeViewModel;

            if (_viewModel is null)
                return;

            _viewModel.PropertyChanged += OnPropertyChanged;

            UpdateAppearance(_viewModel.State);
        };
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

        CircleBorder.Width = dimmed
            ? settings.DimSize
            : settings.Size;

        CircleBorder.Height = dimmed
            ? settings.DimSize
            : settings.Size;

        CircleBorder.Opacity = dimmed
            ? settings.DimOpacity
            : settings.Opacity;

        EyeImage.IsVisible = !dimmed;
    }

    private void OnPointerEntered(
        object? sender,
        PointerEventArgs e)
    {
        _viewModel?.OnPointerEntered();
    }

    private void OnPointerExited(
        object? sender,
        PointerEventArgs e)
    {
        _viewModel?.OnPointerExited();
    }

    private void OnPointerPressed(
        object? sender,
        PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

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
}
