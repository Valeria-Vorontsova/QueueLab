using System;
using System.Diagnostics;

namespace QueueLab
{
    public static class BenchmarkRunner
    {
        public static (double avgMsPerCall, long iterations, double totalMs) Run(
            IFunction func, int n, TimeSpan minDuration, int minIterations = 100)
        {
            // Минимальный прогрев для JIT
            func.Evaluate(Math.Min(n, 3));

            // Очистка памяти
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var sw = Stopwatch.StartNew();
            long iterations = 0;

            // Чистые измерения
            while (sw.Elapsed < minDuration || iterations < minIterations)
            {
                func.Evaluate(n);
                iterations++;
            }
            sw.Stop();

            double totalMs = sw.Elapsed.TotalMilliseconds;
            double avgMsPerCall = totalMs / iterations;

            return (avgMsPerCall, iterations, totalMs);
        }
    }
}

