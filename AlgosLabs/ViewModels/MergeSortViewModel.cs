using Algorithms.Lab2.IndividualTasks;
using Algorithms.Services;
using AlgosLabs.Services;
using AlgosLabs.Views;
using Avalonia;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AlgosLabs.ViewModels;

public partial class MergeSortViewModel : ObservableObject
{
    private readonly MergeSortBurlev _algorithm = new();
    private CancellationTokenSource? _cts;
    private DispatcherTimer? _autoPlayTimer;
    private const int AutoPlayIntervalMs = 100;

    [ObservableProperty] private int _n = 32;
    [ObservableProperty] private int _currentStepIndex = -1;
    [ObservableProperty] private string _statusText = "Нажмите «Сортировка» для запуска.";
    [ObservableProperty] private bool _isComputing;
    [ObservableProperty] private bool _isAnimating;
    [ObservableProperty] private bool _isPaused;
    [ObservableProperty] private int _maxN = 50;
    [ObservableProperty] private string _benchmarkStatus = "Нажмите «Построить график».";

    public string AlgorithmName => _algorithm.Name;
    public string AlgorithmDescription => _algorithm.Description;
    public List<MergeSortSnapshot> Snapshots { get; } = new();

    public MergeSortSnapshot? CurrentSnapshot =>
        CurrentStepIndex >= 0 && CurrentStepIndex < Snapshots.Count
            ? Snapshots[CurrentStepIndex] : null;

    public int TotalSteps => Snapshots.Count;

    partial void OnNChanged(int value)
    {
        if (value < 4) N = 4;
        else if (value > _algorithm.MaxN) N = _algorithm.MaxN;
    }

    partial void OnMaxNChanged(int value)
    {
        if (value < 4) MaxN = 4;
        else if (value > _algorithm.MaxN) MaxN = _algorithm.MaxN;
    }

    partial void OnCurrentStepIndexChanged(int value)
    {
        OnPropertyChanged(nameof(CurrentSnapshot));
        OnPropertyChanged(nameof(TotalSteps));
        if (value >= 0 && value < Snapshots.Count)
            StatusText = $"Шаг {value + 1} из {Snapshots.Count}";
    }

    /// <summary>
    /// Запускает сортировку и автоматически начинает анимацию.
    /// </summary>
    [RelayCommand]
    private async Task SortAsync()
    {
        if (IsComputing) return;
        IsComputing = true;
        _cts = new CancellationTokenSource();
        _algorithm.CancellationToken = _cts.Token;
        CurrentStepIndex = -1;
        StatusText = "Вычисление...";

        try
        {
            var data = _algorithm.Generate(N);
            await Task.Run(() => _algorithm.Execute(data, 1), _cts.Token);
            Snapshots.Clear();
            Snapshots.AddRange(_algorithm.Snapshots);
            OnPropertyChanged(nameof(Snapshots));
            CurrentStepIndex = 0;
            IsPaused = false;
            StartAutoPlay();
        }
        catch (OperationCanceledException)
        {
            StatusText = "Вычисление отменено.";
        }
        finally
        {
            IsComputing = false;
            _algorithm.CancellationToken = CancellationToken.None;
        }
    }

    /// <summary>
    /// Ставит анимацию на паузу.
    /// </summary>
    [RelayCommand]
    private void Pause()
    {
        if (_autoPlayTimer?.IsEnabled == true)
        {
            _autoPlayTimer.Stop();
            IsAnimating = false;
            IsPaused = true;
            StatusText = $"Пауза. Шаг {CurrentStepIndex + 1} из {Snapshots.Count}";
        }
    }

    /// <summary>
    /// Возобновляет анимацию после паузы.
    /// </summary>
    [RelayCommand]
    private void Continue()
    {
        if (IsPaused && CurrentStepIndex < Snapshots.Count - 1)
        {
            IsPaused = false;
            StartAutoPlay();
        }
    }

    [RelayCommand]
    private void NextStep()
    {
        _autoPlayTimer?.Stop();
        IsAnimating = false;
        IsPaused = true;
        if (CurrentStepIndex < Snapshots.Count - 1) CurrentStepIndex++;
    }

    [RelayCommand]
    private void PreviousStep()
    {
        _autoPlayTimer?.Stop();
        IsAnimating = false;
        IsPaused = true;
        if (CurrentStepIndex > 0) CurrentStepIndex--;
    }

    [RelayCommand]
    private void GoToStart()
    {
        _autoPlayTimer?.Stop();
        IsAnimating = false;
        IsPaused = true;
        CurrentStepIndex = 0;
    }

    [RelayCommand]
    private void GoToEnd()
    {
        _autoPlayTimer?.Stop();
        IsAnimating = false;
        IsPaused = true;
        CurrentStepIndex = Math.Max(0, Snapshots.Count - 1);
    }

    private void StartAutoPlay()
    {
        _autoPlayTimer?.Stop();
        IsAnimating = true;
        IsPaused = false;

        _autoPlayTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(AutoPlayIntervalMs)
        };

        _autoPlayTimer.Tick += (s, e) =>
        {
            if (CurrentStepIndex < Snapshots.Count - 1)
            {
                CurrentStepIndex++;
            }
            else
            {
                _autoPlayTimer?.Stop();
                IsAnimating = false;
                IsPaused = false;
                StatusText = $"Анимация завершена. Всего шагов: {Snapshots.Count}";
            }
        };

        _autoPlayTimer.Start();
        StatusText = $"Анимация запущена. Шаг {CurrentStepIndex + 1} из {Snapshots.Count}";
    }

    [RelayCommand]
    private async Task RunBenchmarkAsync()
    {
        if (IsComputing) return;
        try
        {
            var points = await Task.Run(() =>
                MergeSortBenchmarkService.Measure(MaxN, 1));
            var chartData = new ChartDataModel();
            chartData.SeriesList.Add(new SeriesData("Merge Sort", points));
            new ChartWindow
            {
                DataContext = new ChartWindowViewModel(
                    chartData, "Время сортировки слиянием", "N", "Время (мс)")
            }.Show();
            var last = points.LastOrDefault();
            BenchmarkStatus = last == null ? "Нет данных."
                : $"Измерено N = 4…{last.N}; при N = {last.N} — {last.AverageTimeMs:0.##} мс.";
        }
        catch (Exception ex)
        {
            BenchmarkStatus = $"Ошибка: {ex.Message}";
        }
    }
}