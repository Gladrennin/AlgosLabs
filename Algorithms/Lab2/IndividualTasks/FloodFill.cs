using System;
using System.Collections.Generic;
using Algorithms.Interfaces;
using Algorithms.Lab2.Infrastructure;

namespace Algorithms.Lab2.IndividualTasks;

public sealed class FloodFill : IAlgorithm<int>, IIndividualAlgorithm
{
    public const int MaxSupportedN = 50;

    public RecursionTracker Tracker { get; } = new RecursionTracker();

    public string Id => "flood-fill";
    public string Name => "Заливка области (Журкина)";
    public int MaxN => MaxSupportedN;

    public string Description =>
        "Рекурсивный обход связной области на 2D-сетке (DFS). " +
        "Демонстрирует работу с многомерными массивами и контроль глубины рекурсии.";

    public (int[,] InitialGrid, List<(int X, int Y)> Steps) GenerateData(int n)
    {
        Tracker.Reset();

        int size = n;
        int[,] grid = new int[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                grid[i, j] = (i == 0 || i == size - 1 || j == 0 || j == size - 1) ? 2 : 1;
            }
        }

        var steps = new List<(int, int)>();
        int[,] simGrid = (int[,])grid.Clone();
        int startX = size / 2;
        int startY = size / 2;

        CollectSteps(simGrid, startX, startY, targetColor: 1, newColor: 9, steps);

        return (grid, steps);
    }

    private void CollectSteps(int[,] grid, int x, int y, int targetColor, int newColor, List<(int, int)> steps)
    {
        Tracker.EnterCall("CollectSteps", $"x={x}, y={y}");

        if (x < 0 || x >= grid.GetLength(0) || y < 0 || y >= grid.GetLength(1))
        {
            Tracker.ExitCall("выход за границы");
            return;
        }
        if (grid[x, y] != targetColor)
        {
            Tracker.ExitCall("цвет не совпадает");
            return;
        }

        steps.Add((x, y));
        grid[x, y] = newColor;

        CollectSteps(grid, x + 1, y, targetColor, newColor, steps);
        CollectSteps(grid, x - 1, y, targetColor, newColor, steps);
        CollectSteps(grid, x, y + 1, targetColor, newColor, steps);
        CollectSteps(grid, x, y - 1, targetColor, newColor, steps);

        Tracker.ExitCall("успешно заполнено");
    }

    public int[,] LastGrid { get; private set; } = null!;
    public List<(int X, int Y)> FillHistory { get; private set; } = null!;

    public int Generate(int n) => Math.Max(3, Math.Min(n, MaxSupportedN));

    public void Execute(int n, int step)
    {
        var (initialGrid, steps) = GenerateData(n);
        LastGrid = initialGrid;
        FillHistory = steps;
        GC.KeepAlive(LastGrid);
    }
}