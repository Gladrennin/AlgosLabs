using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Algorithms.Lab2.IndividualTasks;
using Algorithms.Lab2.Infrastructure;
using AlgosLabs.Services;
using AlgosLabs.Views;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlgosLabs.ViewModels;

public partial class FloodFillViewModel : ObservableObject
{
    public const int MaxSupportedN = FloodFill.MaxSupportedN;
    public int MaxN => MaxSupportedN;

    [ObservableProperty] private int _n = 10;
    [ObservableProperty] private int _maxBenchmarkN = MaxSupportedN;
    [ObservableProperty] private string _resultText = "Нажмите «Вычислить», чтобы начать анимацию.";
    [ObservableProperty] private string _benchmarkStatus = "Нажмите «Построить график», чтобы измерить время.";
    [ObservableProperty] private string _visualizationInfo = "";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _isAnimating;
    [ObservableProperty] private int[,] _gridData = null!;
    [ObservableProperty] private int _gridSize;

    [ObservableProperty] private RecursionNode? _recursionTreeRoot;
    [ObservableProperty] private int _totalRecursiveCalls;

    public event Action<int, int, int>? CellUpdated;

    private DispatcherTimer? _animationTimer;
    private List<(int X, int Y)> _steps = new();
    private int _currentStepIndex;

    public string NRangeText => $"от 3 до {MaxSupportedN}";
    public string MaxNRangeText => $"от 3 до {MaxSupportedN}";

    partial void OnNChanged(int value)
    {
        if (value < 3) N = 3;
        if (value > MaxSupportedN) N = MaxSupportedN;
    }

    partial void OnMaxBenchmarkNChanged(int value)
    {
        if (value < 3) MaxBenchmarkN = 3;
        if (value > MaxSupportedN) MaxBenchmarkN = MaxSupportedN;
    }

    [RelayCommand]
    private async Task ComputeAsync()
    {
        if (IsBusy || IsAnimating) return;
        IsBusy = true;
        _animationTimer?.Stop();
        IsAnimating = false;

        try
        {
            var n = N;
            var algo = new FloodFill();

            algo.Tracker.OnTreeUpdated += () =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    RecursionTreeRoot = algo.Tracker.Root;
                    TotalRecursiveCalls = algo.Tracker.TotalCalls;
                });
            };

            var (initialGrid, steps) = await Task.Run(() => algo.GenerateData(n));
            GridData = initialGrid;
            GridSize = n;
            _steps = steps;
            _currentStepIndex = 0;

            RecursionTreeRoot = algo.Tracker.Root;
            TotalRecursiveCalls = algo.Tracker.TotalCalls;

            VisualizationInfo = $"Сетка {n}×{n}. Всего шагов: {_steps.Count}. Запуск анимации...";
            ResultText = $"Заливка области размером {n}×{n} запущена.";

            IsAnimating = true;
            StartAnimation();
        }
        catch (Exception ex)
        {
            ResultText = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void StopAnimation()
    {
        if (!IsAnimating) return;
        _animationTimer?.Stop();
        IsAnimating = false;

        for (int i = _currentStepIndex; i < _steps.Count; i++)
        {
            var (x, y) = _steps[i];
            GridData[x, y] = 9;
            CellUpdated?.Invoke(x, y, 9);
        }

        _currentStepIndex = _steps.Count;
        VisualizationInfo = $"Анимация остановлена. Залито {_steps.Count} пикселей.";
        ResultText = $"Заливка области размером {GridSize}×{GridSize} завершена досрочно.";
    }

    private void StartAnimation()
    {
        if (_steps.Count == 0)
        {
            VisualizationInfo = "Нет шагов для анимации.";
            IsAnimating = false;
            return;
        }

        int delayMs = 30;
        _animationTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(delayMs), DispatcherPriority.Normal, (s, e) =>
        {
            if (_currentStepIndex < _steps.Count)
            {
                var (x, y) = _steps[_currentStepIndex];
                GridData[x, y] = 9;
                CellUpdated?.Invoke(x, y, 9);
                _currentStepIndex++;
                VisualizationInfo = $"Шаг {_currentStepIndex} из {_steps.Count}";
            }
            else
            {
                _animationTimer?.Stop();
                IsAnimating = false;
                VisualizationInfo = $"Анимация завершена! Залито {_steps.Count} пикселей.";
                ResultText = $"Заливка области размером {GridSize}×{GridSize} успешно выполнена.";
            }
        });

        _animationTimer.Start();
    }

    [RelayCommand]
    private async Task RunBenchmarkAsync()
    {
        if (IsBusy || IsAnimating) return;
        IsBusy = true;

        try
        {
            var maxN = MaxBenchmarkN;
            var points = await Task.Run(() => FloodFillBenchmarkService.Measure(maxN, 1));
            var chartData = new ChartDataModel();
            chartData.SeriesList.Add(new SeriesData("Заливка области (Flood Fill)", points));

            var chartWindow = new ChartWindow
            {
                DataContext = new ChartWindowViewModel(
                    chartData,
                    "Время рекурсивной заливки области (Flood Fill)",
                    "Размер сетки (N x N)",
                    "Время выполнения (мс)")
            };
            chartWindow.Show();

            var last = points.LastOrDefault();
            BenchmarkStatus = last == null
                ? "Нет данных для построения графика."
                : $"Измерено N = 3…{last.N}; при N = {last.N} — {last.AverageTimeMs:0.##} мс.";
        }
        catch (Exception ex)
        {
            BenchmarkStatus = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}