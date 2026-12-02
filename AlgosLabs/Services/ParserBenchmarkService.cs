using System;
using System.Collections.Generic;
using System.Diagnostics;
using Algorithms.Lab2.IndividualTasks.Parsing;
using Algorithms.Services;

namespace AlgosLabs.Services;

/// <summary>
///     Замеряет только разбор выражений, без работы интерфейса и построения AST-представления.
///     Для устойчивости на быстрых операциях каждая точка измеряется несколькими сериями,
///     крайние значения отбрасываются, а результат усредняется.
/// </summary>
public static class ParserBenchmarkService
{
    private const int SeriesCount = 5;
    private const int InnerIterations = 25;

    /// <summary>Замер зависимости времени разбора от длины плоской цепочки операций.</summary>
    public static List<BenchmarkResultPoint> MeasureFlat(int maxLength, int step)
    {
        return Measure(maxLength, step, ExpressionGenerator.Flat, RecursiveDescentParser.MaxSupportedLength);
    }

    /// <summary>Замер зависимости времени разбора от глубины вложенности скобок.</summary>
    public static List<BenchmarkResultPoint> MeasureNested(int maxDepth, int step)
    {
        return Measure(maxDepth, step, ExpressionGenerator.Nested, RecursiveDescentParser.MaxSupportedDepth);
    }

    private static List<BenchmarkResultPoint> Measure(
        int maxN,
        int step,
        Func<int, string> buildExpression,
        int maxSupported)
    {
        var limit = Math.Clamp(maxN, 1, maxSupported);
        var nStep = Math.Max(1, step);
        var result = new List<BenchmarkResultPoint>();

        // Прогрев JIT: первый разбор заметно медленнее из-за компиляции.
        var warmup = buildExpression(Math.Min(10, limit));
        for (var i = 0; i < 5; i++) RecursiveDescentParser.Parse(warmup);

        var stopwatch = new Stopwatch();
        var series = new double[SeriesCount];

        for (var n = 1; n <= limit; n += nStep)
        {
            var expression = buildExpression(n);

            // Сборка мусора вынесена за пределы секундомера.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            for (var run = 0; run < SeriesCount; run++)
            {
                stopwatch.Restart();
                for (var i = 0; i < InnerIterations; i++)
                {
                    var ast = RecursiveDescentParser.Parse(expression);
                    GC.KeepAlive(ast);
                }
                stopwatch.Stop();
                series[run] = stopwatch.Elapsed.TotalMilliseconds / InnerIterations;
            }

            // Отбрасываем самую быструю и самую медленную серии: они чаще всего содержат шум ОС.
            Array.Sort(series);
            var average = 0.0;
            for (var i = 1; i < SeriesCount - 1; i++) average += series[i];
            average /= SeriesCount - 2;

            result.Add(new BenchmarkResultPoint(n, average));
        }

        return result;
    }
}
