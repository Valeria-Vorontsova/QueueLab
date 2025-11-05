using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using QueueLab.Queues;

namespace QueueLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
                var culture = CultureInfo.InvariantCulture;

                //RunBenchmarkIncremental("input_rnd.txt", "benchmark_incremental_rnd.csv");
                RunBenchmarkPartialDequeue();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        // ======================================================
        // замер с шагом 1000 (до 50 000 операций)
        // ======================================================
        static void RunBenchmarkIncremental(string inputPath, string outCsv)
        {
            var culture = CultureInfo.InvariantCulture;
            int maxOps = 50000;
            int step = 1000;
            TimeSpan perTestDuration = TimeSpan.FromSeconds(1);

            // если файла нет — создаём обычный набор
            if (!File.Exists(inputPath))
                GenRandomInput(inputPath, maxOps);

            var allOps = OpParser.ParseInput(inputPath);
            Console.WriteLine($"Загружено {allOps.Count} операций.\n");

            using var sw = new StreamWriter(outCsv, false, Encoding.UTF8);
            sw.WriteLine("queue_type,operation_count,avg_ms_per_call,total_ms,iterations,measurement_index,total_elapsed_sec");

            Stopwatch totalSw = Stopwatch.StartNew();
            int measurementIndex = 0;

            for (int opCount = step; opCount <= maxOps; opCount += step)
            {
                if (opCount > allOps.Count)
                {
                    Console.WriteLine($"Пропуск {opCount} — данных меньше ({allOps.Count}).");
                    continue;
                }

                measurementIndex++;
                Console.WriteLine($"[{DateTime.Now:T}] ► Замер {measurementIndex}: {opCount} операций");

                var opsSubset = allOps.Take(opCount).ToList();

                // ListQueue 
                var listQueueFunc = new QueueFunction(() => new ListQueue(), new List<Op>(opsSubset));
                var listResult = BenchmarkRunner.Run(listQueueFunc, 1, perTestDuration);

                // StdQueue
                var stdQueueFunc = new QueueFunction(() => new StdQueue(), new List<Op>(opsSubset));
                var stdResult = BenchmarkRunner.Run(stdQueueFunc, 1, perTestDuration);

                // запись 
                sw.WriteLine(string.Format(culture,
                    "ListQueue,{0},{1:F6},{2:F6},{3},{4},{5:F1}",
                    opCount, listResult.avgMsPerCall, listResult.totalMs,
                    listResult.iterations, measurementIndex, totalSw.Elapsed.TotalSeconds));

                sw.WriteLine(string.Format(culture,
                    "StdQueue,{0},{1:F6},{2:F6},{3},{4},{5:F1}",
                    opCount, stdResult.avgMsPerCall, stdResult.totalMs,
                    stdResult.iterations, measurementIndex, totalSw.Elapsed.TotalSeconds));

                sw.Flush();

                double ratio = listResult.avgMsPerCall / stdResult.avgMsPerCall;
                Console.WriteLine($"   List={listResult.avgMsPerCall:F6} ms | Std={stdResult.avgMsPerCall:F6} ms → {ratio:F1}×\n");

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }

            totalSw.Stop();
            Console.WriteLine($"\n Замеры завершены за {totalSw.Elapsed.TotalMinutes:F1} мин.");
            Console.WriteLine($"Результаты сохранены в '{outCsv}'");
        }

        // =========================================
        // Генерация случайного файла
        // =========================================
        static void GenRandomInput(string path, int totalOps)
        {
            string[] words = { "apple", "banana", "orange", "pear", "grape", "kiwi", "mango", "plum", "melon" };
            var rnd = new Random();
            var tokens = new List<string>(totalOps);
            int currentSize = 0;

            for (int i = 0; i < totalOps; i++)
            {
                // 50/50 шанс выбрать enqueue или dequeue
                bool doDequeue = rnd.NextDouble() < 0.5 && currentSize > 0;

                if (doDequeue)
                {
                    tokens.Add("2"); // dequeue
                    currentSize--;
                }
                else
                {
                    string value = rnd.NextDouble() < 0.5
                        ? rnd.Next(1, 1_000_000).ToString()
                        : words[rnd.Next(words.Length)];
                    tokens.Add($"1,{value}");
                    currentSize++;
                }
            }

            File.WriteAllText(path, string.Join(" ", tokens));
            Console.WriteLine($"Создан случайный файл {path}: {totalOps} .");
        }


        // =========================================
        // частичное удаление
        // =========================================
        static void RunBenchmarkPartialDequeue()
        {
            var culture = CultureInfo.InvariantCulture;

            string inputPath = "input_partial1.txt";
            string outCsv = "benchmark_partial1.csv";
            TimeSpan perTestDuration = TimeSpan.FromSeconds(2);
            // можно менять размеры
            int start = 50_000;
            int end = 200_000;
            int step = 5_000;
            int[] opCounts = Enumerable.Range(0, (end - start) / step + 1)
                                       .Select(i => start + i * step)
                                       .ToArray();


            GenPartialDequeue(inputPath, totalOps: 2_000_000, dequeueFraction: 0.5);
            var allOps = OpParser.ParseInput(inputPath);
            Console.WriteLine($"Загружено {allOps.Count} операций.\n");

            using var sw = new StreamWriter(outCsv, false, Encoding.UTF8);
            sw.WriteLine("queue_type,operation_count,avg_ms_per_call,total_ms,iterations,measurement_index,total_elapsed_sec");

            Stopwatch totalSw = Stopwatch.StartNew();
            int measurementIndex = 0;

            foreach (int opCount in opCounts)
            {
                if (opCount > allOps.Count)
                    continue;

                measurementIndex++;
                var opsSubset = allOps.Take(opCount).ToList();

                var listQueueFunc = new QueueFunction(() => new ListQueue(), new List<Op>(opsSubset));
                var listResult = BenchmarkRunner.Run(listQueueFunc, 1, perTestDuration);

                var stdQueueFunc = new QueueFunction(() => new StdQueue(), new List<Op>(opsSubset));
                var stdResult = BenchmarkRunner.Run(stdQueueFunc, 1, perTestDuration);

                sw.WriteLine(string.Format(culture,
                    "ListQueue,{0},{1:F6},{2:F6},{3},{4},{5:F1}",
                    opCount, listResult.avgMsPerCall, listResult.totalMs,
                    listResult.iterations, measurementIndex, totalSw.Elapsed.TotalSeconds));

                sw.WriteLine(string.Format(culture,
                    "StdQueue,{0},{1:F6},{2:F6},{3},{4},{5:F1}",
                    opCount, stdResult.avgMsPerCall, stdResult.totalMs,
                    stdResult.iterations, measurementIndex, totalSw.Elapsed.TotalSeconds));
            }

            totalSw.Stop();
            Console.WriteLine($"\n Бенчмарк завершён за {totalSw.Elapsed.TotalMinutes:F1} мин.");
        }

        static void GenPartialDequeue(string path, int totalOps, double dequeueFraction = 0.5)
        {
            string[] words =
            {
                "apple","banana","orange","pear","grape","kiwi","mango","peach","plum","melon",
                "cherry","strawberry","blueberry","raspberry","watermelon","pineapple","grapefruit","lemon"
            };

            var rnd = new Random();
            var tokens = new List<string>(totalOps);
            int currentSize = 0;

            for (int i = 0; i < totalOps; i++)
            {
                bool doDequeue = currentSize > 0 && rnd.NextDouble() < dequeueFraction;
                if (doDequeue)
                {
                    tokens.Add("2");
                    currentSize--;
                }
                else
                {
                    string value = (rnd.NextDouble() < 0.5)
                        ? rnd.Next(1, 1_000_000).ToString()
                        : words[rnd.Next(words.Length)];
                    tokens.Add($"1,{value}");
                    currentSize++;
                }
            }

            File.WriteAllText(path, string.Join(" ", tokens));
            Console.WriteLine($"Создан {path}: {totalOps} операций, {dequeueFraction:P0} из них — Dequeue.");
        }
    }
}






