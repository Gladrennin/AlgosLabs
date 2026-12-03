using System;
using System.Collections.Generic;
using System.Diagnostics;
using Algorithms.Lab2.IndividualTasks;
using Algorithms.Services;

namespace AlgosLabs.Services;

public static class MergeSortBenchmarkService
{
    public static List<BenchmarkResultPoint> Measure(int maxN, int step)
    {
        var limit = Math.Clamp(maxN, 4, 1000);
        var result = new List<BenchmarkResultPoint>();
        var algo = new MergeSortBurlev();
        algo.Execute(algo.Generate(10), 1);

        var sw = new Stopwatch();
        for (int n = 4; n <= limit; n += Math.Max(1, step))
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            sw.Restart();
            for (int r = 0; r < 3; r++)
            {
                var data = algo.Generate(n);
                algo.Execute(data, 1);
            }
            sw.Stop();
            result.Add(new BenchmarkResultPoint(n, sw.Elapsed.TotalMilliseconds / 3));
        }
        return result;
    }
}