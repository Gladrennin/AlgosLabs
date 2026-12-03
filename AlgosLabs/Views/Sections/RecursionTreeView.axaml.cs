using System;
using System.Collections.Generic;
using System.Linq;
using Algorithms.Lab2.Infrastructure;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace AlgosLabs.Views.Sections;

public partial class RecursionTreeView : UserControl
{
    private const double NodeRadius = 10;
    private const double LevelHeight = 65;
    private const double NodeSpacing = 18;
    private const double HorizontalPadding = 15;
    private const double VerticalPadding = 20;

    public static readonly StyledProperty<RecursionNode?> RootNodeProperty =
        AvaloniaProperty.Register<RecursionTreeView, RecursionNode?>(nameof(RootNode));

    public RecursionNode? RootNode
    {
        get => GetValue(RootNodeProperty);
        set => SetValue(RootNodeProperty, value);
    }

    public RecursionTreeView()
    {
        InitializeComponent();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == RootNodeProperty)
        {
            DrawTree();
        }
    }

    private void DrawTree()
    {
        TreeCanvas.Children.Clear();

        if (RootNode == null || RootNode.Children.Count == 0)
            return;

        int maxDepth = GetMaxDepth(RootNode);
        int leafCount = CountLeaves(RootNode);

        double canvasWidth = leafCount * NodeSpacing + 2 * HorizontalPadding;
        double canvasHeight = (maxDepth + 1) * LevelHeight + 2 * VerticalPadding;

        TreeCanvas.Width = canvasWidth;
        TreeCanvas.Height = canvasHeight;

        var positions = new Dictionary<RecursionNode, Point>();
        int leafIndex = 0;
        CalculatePositions(RootNode, 0, leafIndex, positions);

        DrawConnections(RootNode, positions);
        DrawNodes(RootNode, positions);
    }

    private int GetMaxDepth(RecursionNode node)
    {
        if (node.Children.Count == 0)
            return 0;

        return 1 + node.Children.Max(GetMaxDepth);
    }

    private int CountLeaves(RecursionNode node)
    {
        if (node.Children.Count == 0)
            return 1;

        return node.Children.Sum(CountLeaves);
    }

    private void CalculatePositions(
        RecursionNode node,
        int depth,
        int startLeafIndex,
        Dictionary<RecursionNode, Point> positions)
    {
        double y = VerticalPadding + depth * LevelHeight + NodeRadius;
        double x;

        if (node.Children.Count == 0)
        {
            x = HorizontalPadding + (startLeafIndex + 0.5) * NodeSpacing;
        }
        else
        {
            int currentLeafIndex = startLeafIndex;
            foreach (var child in node.Children)
            {
                CalculatePositions(child, depth + 1, currentLeafIndex, positions);
                currentLeafIndex += CountLeaves(child);
            }

            var firstChildPos = positions[node.Children.First()];
            var lastChildPos = positions[node.Children.Last()];
            x = (firstChildPos.X + lastChildPos.X) / 2;
        }

        positions[node] = new Point(x, y);
    }

    private void DrawConnections(RecursionNode node, Dictionary<RecursionNode, Point> positions)
    {
        foreach (var child in node.Children)
        {
            if (!positions.ContainsKey(node) || !positions.ContainsKey(child))
                continue;

            var parentPos = positions[node];
            var childPos = positions[child];

            var line = new Line
            {
                StartPoint = parentPos,
                EndPoint = childPos,
                Stroke = Brushes.Gray,
                StrokeThickness = 1
            };

            TreeCanvas.Children.Add(line);
            DrawConnections(child, positions);
        }
    }

    private void DrawNodes(RecursionNode node, Dictionary<RecursionNode, Point> positions)
    {
        if (!positions.ContainsKey(node))
            return;

        var pos = positions[node];

        var circle = new Ellipse
        {
            Width = NodeRadius * 2,
            Height = NodeRadius * 2,
            Fill = node.IsCompleted ? Brushes.LightGreen : Brushes.LightBlue,
            Stroke = Brushes.Black,
            StrokeThickness = 1
        };

        Canvas.SetLeft(circle, pos.X - NodeRadius);
        Canvas.SetTop(circle, pos.Y - NodeRadius);
        TreeCanvas.Children.Add(circle);

        var text = new TextBlock
        {
            Text = GetNodeLabel(node),
            FontSize = 7,
            FontWeight = FontWeight.Bold,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };

        Canvas.SetLeft(text, pos.X - NodeRadius);
        Canvas.SetTop(text, pos.Y - NodeRadius / 2);
        TreeCanvas.Children.Add(text);

        foreach (var child in node.Children)
        {
            DrawNodes(child, positions);
        }
    }

    private string GetNodeLabel(RecursionNode node)
    {
        if (node.Parameters.Contains("x=") && node.Parameters.Contains("y="))
        {
            var parts = node.Parameters.Split(',');
            var x = parts[0].Replace("x=", "").Trim();
            var y = parts[1].Replace("y=", "").Trim();
            return $"({x},{y})";
        }

        return node.Depth.ToString();
    }
}