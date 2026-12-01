using System;
using System.Collections.Generic;
using System.Diagnostics;
using Algorithms.Lab2.IndividualTasks;
using Algorithms.Services;

namespace AlgosLabs.Services;

public static class FloodFillBenchmarkService
{
    private const int Runs = 3;

    public static List<BenchmarkResultPoint> Measure(int maxN, int step)
    {
        var limit = Math.Clamp(maxN, 3, FloodFill.MaxSupportedN);
        var nStep = Math.Max(1, step);
        var result = new List<BenchmarkResultPoint>();

        var warmup = new FloodFill();
        warmup.Execute(Math.Min(10, limit), 1);

        var stopwatch = new Stopwatch();

        for (var n = 3; n <= limit; n += nStep)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            stopwatch.Restart();
            for (var run = 0; run < Runs; run++)
            {
                var algo = new FloodFill();
                algo.Execute(n, 1);
            }
            stopwatch.Stop();

            result.Add(new BenchmarkResultPoint(n, stopwatch.Elapsed.TotalMilliseconds / Runs));
        }

        return result;
    }
}