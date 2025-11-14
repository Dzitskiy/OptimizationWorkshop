using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System.Collections.Generic;

namespace CpuProfilingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CPU Profiling Demo ===");
            Console.WriteLine("1. Run BenchmarkDotNet tests");
            Console.WriteLine("2. Run profiling mode (for dotnet-trace)");
            Console.WriteLine("3. Run simple performance test");
            Console.Write("Select option: ");

            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    RunBenchmarks();
                    break;
                case "2":
                    RunProfilingMode();
                    break;
                case "3":
                    RunSimpleTest();
                    break;
                default:
                    Console.WriteLine("Running benchmarks...");
                    RunBenchmarks();
                    break;
            }
        }

        static void RunBenchmarks()
        {
            Console.WriteLine("\n🚀 Starting BenchmarkDotNet...");

            // Запускаем все бенчмарки в проекте
            var summary = BenchmarkRunner.Run<CpuIntensiveOperationsBenchmark>();

            Console.WriteLine("✅ Benchmark completed!");
            Console.WriteLine("Check the results above for performance comparisons.");
        }

        static void RunProfilingMode()
        {
            Console.WriteLine("\n🔍 Starting Profiling Mode...");
            Console.WriteLine("This mode runs operations repeatedly so you can attach dotnet-trace");
            Console.WriteLine("Run this command in another terminal:");
            Console.WriteLine("dotnet-trace collect --process-id <PID> --format speedscope --profile cpu-sampling");
            Console.WriteLine($"Process ID: {Process.GetCurrentProcess().Id}");
            Console.WriteLine("Press Ctrl+C to stop...\n");

            var benchmark = new CpuIntensiveOperationsBenchmark();
            benchmark.Setup();

            int iteration = 0;

            // Бесконечный цикл для сбора трассировки
            while (true)
            {
                iteration++;

                // Чередуем вызовы методов для сбора разнообразных данных
                if (iteration % 3 == 0)
                {
                    benchmark.ProcessWithLinq();
                }
                else if (iteration % 3 == 1)
                {
                    benchmark.ProcessWithManualLoop();
                }
                else
                {
                    benchmark.CalculatePrimes();
                }

                // Периодически выводим прогресс
                if (iteration % 100 == 0)
                {
                    Console.WriteLine($"Iteration {iteration} completed...");
                }

                // Небольшая пауза для имитации реального приложения
                Thread.Sleep(10);
            }
        }

        static void RunSimpleTest()
        {
            Console.WriteLine("\n⚡ Running Simple Performance Test...");

            var benchmark = new CpuIntensiveOperationsBenchmark();
            benchmark.Setup();

            // Прогрев
            benchmark.ProcessWithLinq();
            benchmark.ProcessWithManualLoop();
            benchmark.CalculatePrimes();

            var stopwatch = Stopwatch.StartNew();

            // Тестируем LINQ версию
            stopwatch.Restart();
            var result1 = benchmark.ProcessWithLinq();
            var time1 = stopwatch.ElapsedMilliseconds;

            // Тестируем ручную версию
            stopwatch.Restart();
            var result2 = benchmark.ProcessWithManualLoop();
            var time2 = stopwatch.ElapsedMilliseconds;

            // Тестируем вычисление простых чисел
            stopwatch.Restart();
            var primes = benchmark.CalculatePrimes();
            var time3 = stopwatch.ElapsedMilliseconds;

            Console.WriteLine($"LINQ method: {time1} ms, Result: {result1}");
            Console.WriteLine($"Manual method: {time2} ms, Result: {result2}");
            Console.WriteLine($"Prime calculation: {time3} ms, Found {primes.Count} primes");
            Console.WriteLine($"Manual method is {(double)time1 / time2:F2}x faster");
        }
    }

    [MemoryDiagnoser]
    [RankColumn]
    public class CpuIntensiveOperationsBenchmark
    {
        private int[] _data;
        private List<int> _numberList;

        [GlobalSetup]
        public void Setup()
        {
            // Генерируем тестовые данные
            var random = new Random(42);
            _data = Enumerable.Range(0, 1000)
                             .Select(_ => random.Next(1, 1000))
                             .ToArray();

            _numberList = Enumerable.Range(1, 500).ToList();
        }

        [Benchmark(Baseline = true)]
        public double ProcessWithLinq()
        {
            // Неэффективная цепочка LINQ операций
            return _data
                .Where(x => x % 2 == 0)           // Фильтрация
                .Select(x => Math.Pow(x, 2))      // Возведение в квадрат
                .OrderBy(x => x)                  // Сортировка
                .Select(x => Math.Sqrt(x))        // Квадратный корень
                .Where(x => x > 10)               // Дополнительная фильтрация
                .Select(x => Math.Log(x + 1))     // Логарифм
                .Average();                       // Среднее значение
        }

        [Benchmark]
        public double ProcessWithManualLoop()
        {
            // Эквивалентная логика, реализованная вручную
            int count = _data.Length;
            var temp = new List<double>(count);

            // Фильтрация и преобразование за один проход
            for (int i = 0; i < count; i++)
            {
                if (_data[i] % 2 == 0)
                {
                    double squared = _data[i] * _data[i];
                    double sqrt = Math.Sqrt(squared);

                    if (sqrt > 10)
                    {
                        double logged = Math.Log(sqrt + 1);
                        temp.Add(logged);
                    }
                }
            }

            // Сортировка
            temp.Sort();

            // Вычисление среднего
            if (temp.Count == 0) return 0;

            double sum = 0;
            for (int i = 0; i < temp.Count; i++)
            {
                sum += temp[i];
            }

            return sum / temp.Count;
        }

        [Benchmark]
        public List<int> CalculatePrimes()
        {
            // Вычисление простых чисел - CPU интенсивная операция
            var primes = new List<int>();

            foreach (var number in _numberList)
            {
                if (IsPrime(number))
                {
                    primes.Add(number);
                }
            }

            return primes;
        }

        private bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            var boundary = (int)Math.Floor(Math.Sqrt(number));

            for (int i = 3; i <= boundary; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        // Дополнительный метод для демонстрации рекурсивных вызовов
        [Benchmark]
        public long CalculateFibonacci()
        {
            // Неэффективная рекурсивная реализация для демонстрации стековых вызовов
            return Fibonacci(15);
        }

        private long Fibonacci(int n)
        {
            if (n <= 1) return n;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }
    }

    // Дополнительный бенчмарк для строковых операций
    [MemoryDiagnoser]
    public class StringOperationsBenchmark
    {
        private string[] _words;

        [GlobalSetup]
        public void Setup()
        {
            _words = new string[]
            {
                "hello", "world", "cpu", "profiling", "benchmark",
                "performance", "optimization", "dotnet", "trace"
            };
        }

        [Benchmark]
        public string ProcessStringsWithLinq()
        {
            // Неэффективная обработка строк с LINQ
            return _words
                .Where(w => w.Length > 3)
                .Select(w => w.ToUpper())
                .OrderBy(w => w)
                .Aggregate("", (current, next) => current + next + "_");
        }

        [Benchmark]
        public string ProcessStringsManually()
        {
            // Оптимизированная версия
            var filtered = new List<string>();
            foreach (var word in _words)
            {
                if (word.Length > 3)
                {
                    filtered.Add(word.ToUpper());
                }
            }

            filtered.Sort();

            var result = new System.Text.StringBuilder();
            foreach (var word in filtered)
            {
                result.Append(word);
                result.Append('_');
            }

            return result.ToString();
        }
    }
}