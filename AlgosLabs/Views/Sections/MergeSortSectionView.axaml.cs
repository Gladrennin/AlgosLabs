using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using AlgosLabs.ViewModels;
using Algorithms.Lab2.IndividualTasks;

namespace AlgosLabs.Views.Sections;

public partial class MergeSortSectionView : UserControl
{
    private MergeSortViewModel? ViewModel => DataContext as MergeSortViewModel;
    private Canvas? _canvas;

    public MergeSortSectionView()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        _canvas = this.FindControl<Canvas>("VisualizationCanvas");

        if (ViewModel != null)
        {
            ViewModel.PropertyChanged += (s, args) =>
            {
                if (args.PropertyName == nameof(MergeSortViewModel.CurrentStepIndex) ||
                    args.PropertyName == nameof(MergeSortViewModel.Snapshots))
                    DrawVisualization();
            };
        }

        this.SizeChanged += (s, args) => DrawVisualization();
        DrawVisualization();
    }

    private void DrawVisualization()
    {
        if (_canvas == null) return;
        _canvas.Children.Clear();

        var snapshot = ViewModel?.CurrentSnapshot;
        if (snapshot == null) return;

        var array = snapshot.Data;
        if (array.Length == 0) return;

        double w = _canvas.Bounds.Width;
        double h = _canvas.Bounds.Height;
        if (w <= 0 || h <= 0) return;

        int max = array.Max();
        double barW = w / array.Length;
        double pad = Math.Max(1, barW * 0.1);
        double actualW = Math.Clamp(barW - pad, 1, 40);
        bool showLabels = actualW >= 14 && array.Length <= 64;

        for (int i = 0; i < array.Length; i++)
        {
            double barH = Math.Max(1, (array[i] / (double)max) * (h - 30));
            double x = i * barW + (barW - actualW) / 2;
            double y = h - barH - 10;

            _canvas.Children.Add(new Rectangle
            {
                Width = actualW,
                Height = barH,
                Fill = new SolidColorBrush(GetColor(i, snapshot)),
                [Canvas.LeftProperty] = x,
                [Canvas.TopProperty] = y
            });

            if (showLabels)
            {
                _canvas.Children.Add(new TextBlock
                {
                    Text = array[i].ToString(),
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Colors.Black),
                    [Canvas.LeftProperty] = x + actualW / 2 - 6,
                    [Canvas.TopProperty] = y - 14
                });
            }
        }
    }

    private static Color GetColor(int i, MergeSortSnapshot s)
    {
        if (s.IsSorted) return Color.Parse("#95A5A6");
        if (i == s.ComparingIndex1 || i == s.ComparingIndex2) return Color.Parse("#E74C3C");
        if (i >= s.RangeLeft && i <= s.RangeRight && s.RangeLeft != s.RangeRight)
            return Color.Parse("#F39C12");
        return Color.Parse("#4A90D9");
    }
}