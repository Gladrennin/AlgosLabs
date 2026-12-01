using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AlgosLabs.ViewModels;
using System;
using System.ComponentModel;

namespace AlgosLabs.Views.Sections;

public partial class FloodFillSectionView : UserControl
{
    private Grid _visualizationGrid = null!;
    private Border _gridContainer = null!;
    private Border[,] _cells = null!;

    public FloodFillSectionView()
    {
        InitializeComponent();

        _gridContainer = this.FindControl<Border>("GridContainer")!;
        _visualizationGrid = new Grid();
        _visualizationGrid.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        _visualizationGrid.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        _gridContainer.Child = _visualizationGrid;
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is FloodFillViewModel vm)
        {
            vm.PropertyChanged += OnViewModelPropertyChanged;
            vm.CellUpdated += OnCellUpdated;

            if (vm.GridData != null && vm.GridSize > 0)
                RebuildGrid(vm.GridData, vm.GridSize);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not FloodFillViewModel vm) return;

        if (e.PropertyName == nameof(FloodFillViewModel.GridData) ||
            e.PropertyName == nameof(FloodFillViewModel.GridSize))
        {
            if (vm.GridData != null && vm.GridSize > 0)
                RebuildGrid(vm.GridData, vm.GridSize);
        }
    }

    private void OnCellUpdated(int x, int y, int value)
    {
        if (_cells != null && x < _cells.GetLength(0) && y < _cells.GetLength(1))
        {
            _cells[x, y].Background = GetColor(value);
        }
    }

    private void RebuildGrid(int[,] gridData, int size)
    {
        _visualizationGrid.Children.Clear();
        _visualizationGrid.RowDefinitions.Clear();
        _visualizationGrid.ColumnDefinitions.Clear();

        int cellSize = 20;
        int totalSize = size * cellSize;

        _visualizationGrid.Width = totalSize;
        _visualizationGrid.Height = totalSize;

        _cells = new Border[size, size];

        for (int i = 0; i < size; i++)
        {
            _visualizationGrid.RowDefinitions.Add(new RowDefinition(new GridLength(cellSize)));
            _visualizationGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(cellSize)));
        }

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                var border = new Border
                {
                    Width = cellSize,
                    Height = cellSize,
                    Margin = new Thickness(1),
                    Background = GetColor(gridData[i, j])
                };
                Grid.SetRow(border, i);
                Grid.SetColumn(border, j);
                _visualizationGrid.Children.Add(border);
                _cells[i, j] = border;
            }
        }
    }

    private static IBrush GetColor(int value)
    {
        return value switch
        {
            1 => Brushes.LightBlue,
            2 => Brushes.Gray,
            9 => Brushes.Orange,
            _ => Brushes.White
        };
    }
}