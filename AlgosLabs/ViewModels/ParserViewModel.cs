using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Algorithms.Lab2.IndividualTasks.Parsing;
using Algorithms.Lab2.IndividualTasks.Parsing.Ast;
using AlgosLabs.Services;
using AlgosLabs.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AlgosLabs.ViewModels;

/// <summary>
///     Состояние раздела индивидуального задания второй лабораторной работы:
///     разбор арифметического выражения рекурсивным спуском, вывод AST и замер времени.
/// </summary>
public partial class ParserViewModel : ObservableObject
{
    public const int MaxFlatLengthSupported = RecursiveDescentParser.MaxSupportedLength;
    public const int MaxNestingDepthSupported = RecursiveDescentParser.MaxSupportedDepth;
    private const int MinBenchmarkStep = 10;

    [ObservableProperty] private string _expressionText = "2 + 3 * (4 - 1) / 2";
    [ObservableProperty] private string _parsedExpression = "—";
    [ObservableProperty] private string _statusText = "Введите выражение и нажмите «Разобрать».";
    [ObservableProperty] private string _astText = "AST появится здесь.";
    [ObservableProperty] private string _evaluationText = "—";
    [ObservableProperty] private bool _isBusy;

    [ObservableProperty] private int _maxFlatLength = 2000;
    [ObservableProperty] private int _maxNestingDepth = 200;
    [ObservableProperty] private int _benchmarkStep = 50;
    [ObservableProperty] private string _benchmarkStatus =
        "Нажмите «Построить график», чтобы измерить время разбора.";

    /// <summary>Подпись допустимого диапазона длины плоского выражения.</summary>
    public string FlatLengthRangeText => $"от 1 до {MaxFlatLengthSupported}";

    /// <summary>Подпись допустимого диапазона глубины вложенности.</summary>
    public string NestingDepthRangeText => $"от 1 до {MaxNestingDepthSupported}";

    partial void OnMaxFlatLengthChanged(int value)
    {
        if (value < 1)
        {
            MaxFlatLength = 1;
            return;
        }

        if (value > MaxFlatLengthSupported) MaxFlatLength = MaxFlatLengthSupported;
    }

    partial void OnMaxNestingDepthChanged(int value)
    {
        if (value < 1)
        {
            MaxNestingDepth = 1;
            return;
        }

        if (value > MaxNestingDepthSupported) MaxNestingDepth = MaxNestingDepthSupported;
    }

    partial void OnBenchmarkStepChanged(int value)
    {
        if (value < MinBenchmarkStep) BenchmarkStep = MinBenchmarkStep;
    }

    /// <summary>Подставляет готовый пример и сразу разбирает его.</summary>
    [RelayCommand]
    private async Task UseExampleAsync(string? expression)
    {
        if (string.IsNullOrWhiteSpace(expression)) return;

        ExpressionText = expression;
        await ParseExpressionAsync();
    }

    /// <summary>Очищает поле ввода и возвращает раздел в исходное состояние.</summary>
    [RelayCommand]
    private void ClearExpression()
    {
        if (IsBusy) return;

        ExpressionText = string.Empty;
        ParsedExpression = "—";
        AstText = "AST появится здесь.";
        EvaluationText = "—";
        StatusText = "Введите выражение и нажмите «Разобрать».";
    }

    /// <summary>Разбирает введённое выражение, строит AST и вычисляет значение.</summary>
    [RelayCommand]
    private async Task ParseExpressionAsync()
    {
        if (IsBusy) return;

        IsBusy = true;
        var input = ExpressionText;
        ParsedExpression = string.IsNullOrWhiteSpace(input) ? "—" : input;

        try
        {
            var result = await Task.Run(() => ParseAndEvaluate(input));
            AstText = result.AstText;
            EvaluationText = result.EvaluationText;
            StatusText = result.Evaluated
                ? "Выражение корректно."
                : "Выражение корректно, но вычислить его не удалось.";
        }
        catch (ParseException ex)
        {
            AstText = "AST не построено.";
            EvaluationText = "—";
            StatusText = $"Ошибка в позиции {ex.Position + 1}: {ex.Message}";
        }
        catch (Exception ex)
        {
            AstText = "AST не построено.";
            EvaluationText = "—";
            StatusText = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Измеряет время разбора плоских и вложенных выражений и открывает график.</summary>
    [RelayCommand]
    private async Task RunParserBenchmarkAsync()
    {
        if (IsBusy) return;

        IsBusy = true;
        try
        {
            var maxFlatLength = MaxFlatLength;
            var maxNestingDepth = MaxNestingDepth;
            var step = BenchmarkStep;

            var (flat, nested) = await Task.Run(() =>
            {
                var flatPoints = ParserBenchmarkService.MeasureFlat(maxFlatLength, step);
                var nestedPoints = ParserBenchmarkService.MeasureNested(maxNestingDepth, step);
                return (flatPoints, nestedPoints);
            });

            var chartData = new ChartDataModel();
            var approximationService = new ApproximationService();

            chartData.SeriesList.Add(new SeriesData(
                "Плоская цепочка операций",
                flat,
                approximationService.Fit(flat, ComplexityType.Linear)));

            chartData.SeriesList.Add(new SeriesData(
                "Глубокая вложенность скобок",
                nested,
                approximationService.Fit(nested, ComplexityType.Linear)));

            var chartWindow = new ChartWindow
            {
                DataContext = new ChartWindowViewModel(
                    chartData,
                    "Время рекурсивного нисходящего разбора",
                    "Длина цепочки / глубина вложенности (N)",
                    "Время разбора (мс)")
            };
            chartWindow.Show();

            var lastFlat = flat.LastOrDefault();
            var lastNested = nested.LastOrDefault();
            BenchmarkStatus = lastFlat == null || lastNested == null
                ? "Нет данных для построения графика."
                : $"Плоская цепочка: N = 1…{lastFlat.N}, при N = {lastFlat.N} — " +
                  $"{lastFlat.AverageTimeMs:0.####} мс. Вложенность: N = 1…{lastNested.N}, " +
                  $"при N = {lastNested.N} — {lastNested.AverageTimeMs:0.####} мс.";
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

    private static ParseResult ParseAndEvaluate(string input)
    {
        var ast = RecursiveDescentParser.Parse(input);
        var astText = AstPrinter.ToTree(ast);

        try
        {
            var value = AstEvaluator.Evaluate(ast);
            return new ParseResult(astText, Format(value), true);
        }
        catch (DivideByZeroException ex)
        {
            return new ParseResult(astText, $"Ошибка вычисления: {ex.Message}", false);
        }
    }

    private static string Format(double value) => value.ToString("G", CultureInfo.InvariantCulture);

    private readonly record struct ParseResult(string AstText, string EvaluationText, bool Evaluated);
}
