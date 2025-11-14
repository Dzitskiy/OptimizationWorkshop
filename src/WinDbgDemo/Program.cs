using System;
using System.Threading;
using System.Collections.Generic;
using System.Diagnostics;

namespace AdvancedDebuggingDemo
{
    class Program
    {
        private static readonly object _lock1 = new object();
        private static readonly object _lock2 = new object();
        private static List<DataItem> _leakingList = new List<DataItem>();
        private static Timer _leakTimer;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Advanced Debugging Demo ===");
            Console.WriteLine("Process ID: " + Process.GetCurrentProcess().Id);
            Console.WriteLine("1. Create deadlock");
            Console.WriteLine("2. Create memory leak");
            Console.WriteLine("3. Create crash");
            Console.WriteLine("4. Run all scenarios");
            Console.Write("Select option: ");

            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    CreateDeadlock();
                    break;
                case "2":
                    CreateMemoryLeak();
                    break;
                case "3":
                    CreateCrash();
                    break;
                case "4":
                    RunAllScenarios();
                    break;
                default:
                    Console.WriteLine("Running all scenarios...");
                    RunAllScenarios();
                    break;
            }
        }

        static void CreateDeadlock()
        {
            Console.WriteLine("Creating deadlock...");

            var thread1 = new Thread(() =>
            {
                lock (_lock1)
                {
                    Console.WriteLine("Thread 1 acquired lock1");
                    Thread.Sleep(1000);
                    Console.WriteLine("Thread 1 waiting for lock2");

                    lock (_lock2)  // Дедлок: этот lock никогда не будет получен
                    {
                        Console.WriteLine("Thread 1 acquired lock2");
                    }
                }
            });

            var thread2 = new Thread(() =>
            {
                lock (_lock2)
                {
                    Console.WriteLine("Thread 2 acquired lock2");
                    Thread.Sleep(1000);
                    Console.WriteLine("Thread 2 waiting for lock1");

                    lock (_lock1)  // Дедлок: этот lock никогда не будет получен
                    {
                        Console.WriteLine("Thread 2 acquired lock1");
                    }
                }
            });

            thread1.Start();
            thread2.Start();

            thread1.Join(5000);
            thread2.Join(5000);

            Console.WriteLine("Deadlock created. Process is hanging...");
            Console.ReadLine();
        }

        static void CreateMemoryLeak()
        {
            Console.WriteLine("Creating memory leak...");

            _leakTimer = new Timer(_ =>
            {
                // Утечка: добавляем объекты в статическую коллекцию без очистки
                for (int i = 0; i < 100; i++)
                {
                    var item = new DataItem
                    {
                        Id = Guid.NewGuid(),
                        Buffer = new byte[1024 * 10], // 10 KB
                        Timestamp = DateTime.Now
                    };
                    _leakingList.Add(item);
                }

                Console.WriteLine($"Leaked items: {_leakingList.Count}, " +
                                $"Memory: {GC.GetTotalMemory(false) / 1024 / 1024} MB");
            }, null, 0, 1000);

            Console.WriteLine("Memory leak started. Press Enter to stop...");
            Console.ReadLine();
            _leakTimer?.Dispose();
        }

        static void CreateCrash()
        {
            Console.WriteLine("Creating crash scenario...");

            // Доступ к null ссылке
            string nullString = null;
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Thread.Sleep(2000);
                try
                {
                    Console.WriteLine(nullString.Length); // NullReferenceException
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex}");
                }
            });

            // Stack overflow через рекурсию
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Thread.Sleep(3000);
                CauseStackOverflow(0);
            });

            // Access violation через unsafe код
            ThreadPool.QueueUserWorkItem(_ =>
            {
                Thread.Sleep(4000);
                try
                {
                    CauseAccessViolation();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Exception: {ex}");
                }
            });

            Console.WriteLine("Crash scenarios scheduled. Waiting...");
            Thread.Sleep(10000);
        }

        static void CauseStackOverflow(int depth)
        {
            // Бесконечная рекурсия вызовет StackOverflowException
            var buffer = new byte[1000]; // Используем стек
            CauseStackOverflow(depth + 1);
        }

        private static unsafe void CauseAccessViolation()
        {
            // Небезопасный код, который может вызвать AccessViolation
            byte* ptr = null;
            *ptr = 1; // Попытка записи по нулевому адресу
        }

        static void RunAllScenarios()
        {
            Console.WriteLine("Running all scenarios...");

            // Запускаем все сценарии в разных потоках
            new Thread(CreateDeadlock).Start();
            Thread.Sleep(100);
            new Thread(CreateMemoryLeak).Start();
            Thread.Sleep(100);
            new Thread(CreateCrash).Start();

            Console.WriteLine("All scenarios running. Process will become unstable...");
            Thread.Sleep(30000);
        }
    }

    public class DataItem
    {
        public Guid Id { get; set; }
        public byte[] Buffer { get; set; }
        public DateTime Timestamp { get; set; }
        public List<DataItem> References { get; } = new List<DataItem>();

        // Создаем циклические ссылки для усложнения анализа
        public void CreateCircularReference()
        {
            var item = new DataItem
            {
                Id = Guid.NewGuid(),
                Buffer = new byte[1024 * 5],
                Timestamp = DateTime.Now
            };
            References.Add(item);
            item.References.Add(this); // Циклическая ссылка
        }
    }

    // Класс для демонстрации сложного дедлока
    public class ResourceManager
    {
        private static readonly object _resourceLock = new object();
        private static readonly Dictionary<string, object> _resources = new Dictionary<string, object>();

        public void AcquireResource(string resourceName)
        {
            lock (_resourceLock)
            {
                if (!_resources.ContainsKey(resourceName))
                {
                    _resources[resourceName] = new object();
                }

                var resource = _resources[resourceName];

                // Опасная блокировка: захватываем ресурс без таймаута
                lock (resource)
                {
                    Console.WriteLine($"Resource {resourceName} acquired");
                    // Имитация работы с ресурсом
                    Thread.Sleep(5000);
                }
            }
        }
    }
}