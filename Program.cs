using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Text;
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

                string inputPath = "enqueue_dequeue_big6.txt";
                //string inputPath = "alternating_50k.txt";
                //string inputPath = "input.txt";
                //GenerateInputFile(inputPath);
                GenEnqueueThenDequeue(inputPath, 60000, 60000); // Можно увеличить 
                //GenAlternating(inputPath, 25000);

                string outCsv = "big_enqueue_dequeue6.csv";
                var culture = CultureInfo.InvariantCulture;

                using var sw = new StreamWriter(outCsv, false, Encoding.UTF8);
                sw.WriteLine("queue_type,operation_count,avg_ms_per_call,total_ms,iterations,measurement_index,total_elapsed_sec");

                // бенчмарк на сколько-нибудь минут
                TimeSpan totalDuration = TimeSpan.FromMinutes(30);
                Stopwatch overallSw = Stopwatch.StartNew();
                int measurementIndex = 0;

                while (overallSw.Elapsed < totalDuration)
                {
                    measurementIndex++;

                    // Считываем операции из input.txt
                    var ops = OpParser.ParseInput(inputPath);

                    // ----- ListQueue -----
                    var listQueueFunc = new QueueFunction(() => new ListQueue(), ops);
                    var listResult = BenchmarkRunner.Run(listQueueFunc, 1, TimeSpan.FromSeconds(2));

                    sw.WriteLine(string.Format(culture,
                        "ListQueue,{0},{1:F6},{2:F6},{3},{4},{5:F1}",
                        ops.Count, listResult.avgMsPerCall, listResult.totalMs, listResult.iterations,
                        measurementIndex, overallSw.Elapsed.TotalSeconds));

                    // ----- StdQueue -----
                    var stdQueueFunc = new QueueFunction(() => new StdQueue(), ops);
                    var stdResult = BenchmarkRunner.Run(stdQueueFunc, 1, TimeSpan.FromSeconds(2));

                    sw.WriteLine(string.Format(culture,
                        "StdQueue,{0},{1:F6},{2:F6},{3},{4},{5:F1}",
                        ops.Count, stdResult.avgMsPerCall, stdResult.totalMs, stdResult.iterations,
                        measurementIndex, overallSw.Elapsed.TotalSeconds));

                    sw.Flush();
                    Console.WriteLine($"[{overallSw.Elapsed.TotalMinutes:F1} мин] Измерение {measurementIndex} завершено");
                }

                Console.WriteLine($"Бенчмарк завершен. Результаты сохранены в '{outCsv}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        //====================
        // Генерация input.txt
        //====================

        static void GenerateInputFile(string path, int totalOperations = 50000)
        {
            string[] words = new string[]
            {
                "apple", "banana", "orange", "pear", "grape",
                "kiwi", "mango", "peach", "plum", "melon",
                "cherry", "strawberry", "blueberry", "raspberry",
                "watermelon", "pineapple", "grapefruit", "lemon"
            };

            Random rnd = new Random();
            List<string> tokens = new List<string>();

            for (int i = 0; i < totalOperations; i++)
            {
                int opCode = rnd.Next(1, 6); // 1-5

                if (opCode == 1)
                {
                    bool useNumber = rnd.NextDouble() < 0.5;
                    string value = useNumber
                        ? rnd.Next(1, 101).ToString()
                        : words[rnd.Next(words.Length)];
                    tokens.Add($"1,{value}");
                }
                else
                {
                    tokens.Add(opCode.ToString());
                }
            }

            File.WriteAllText(path, string.Join(" ", tokens));
            Console.WriteLine($"Файл '{path}' с {totalOperations} операциями успешно создан!");
        }

        //====================
        // Генерация файла с созданием большой очередеи, а затем вывода из очереди
        //====================
        static void GenEnqueueThenDequeue(string path, int enqueues, int dequeues)
        {
            string[] words = new[] { "apple", "banana", "orange", "pear", "grape", "kiwi", "mango", "peach", "plum", "melon" };
            var rnd = new Random();
            var tokens = new List<string>(enqueues + dequeues);

            for (int i = 0; i < enqueues; i++)
            {
                bool useNumber = rnd.NextDouble() < 0.5;
                string value = useNumber ? rnd.Next(1, 1_000_000).ToString() : words[rnd.Next(words.Length)];
                tokens.Add($"1,{value}");
            }
            for (int i = 0; i < dequeues; i++) tokens.Add("2");

            File.WriteAllText(path, string.Join(" ", tokens));
            Console.WriteLine($"Created {path}: {enqueues} enqueues, {dequeues} dequeues");
        }


        //======================
        //
        //======================
        static void GenAlternating(string path, int pairs)
        {
            string[] words = new string[]
            {
                "apple", "banana", "orange", "pear", "grape",
                "kiwi", "mango", "peach", "plum", "melon",
                "cherry", "strawberry", "blueberry", "raspberry",
                "watermelon", "pineapple", "grapefruit", "lemon"
            };

            var rnd = new Random();
            var tokens = new List<string>();
            for (int i = 0; i < pairs; i++)
            {
                string value = (rnd.NextDouble() < 0.5) ? rnd.Next(1, 100000).ToString() : words[rnd.Next(words.Length)];
                tokens.Add($"1,{value}");
                tokens.Add("2");
            }
            File.WriteAllText(path, string.Join(" ", tokens));
        }



        // ======================
        // Вспомогательные статистические методы
        // ======================
        static double CalculateMedian(List<double> values)
        {
            if (values == null || values.Count == 0) return 0;
            var sorted = values.OrderBy(x => x).ToArray();
            int mid = sorted.Length / 2;
            return (sorted.Length % 2 == 0)
                ? (sorted[mid - 1] + sorted[mid]) / 2.0
                : sorted[mid];
        }

        static double CalculateStandardDeviation(List<double> values)
        {
            if (values == null || values.Count == 0) return 0;
            double avg = values.Average();
            double sumSq = values.Sum(v => (v - avg) * (v - avg));
            return Math.Sqrt(sumSq / values.Count);
        }
    }
}

