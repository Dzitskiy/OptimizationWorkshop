using System;
using System.Collections.Generic;
using System.Threading;

namespace MemoryLeakDemo
{
    class Program
    {
        private static List<DataProcessor> _processors = new List<DataProcessor>();
        private static CacheManager _cache = new CacheManager();
        private static EventManager _events = new EventManager();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Memory Leak Demo ===");
            Console.WriteLine("Process ID: " + System.Diagnostics.Process.GetCurrentProcess().Id);
            Console.WriteLine("Press any key to start leaking memory...");
            Console.ReadKey();

            StartMemoryLeak();
        }

        static void StartMemoryLeak()
        {
            var random = new Random();
            int iteration = 0;

            while (true)
            {
                iteration++;

                // Утечка 1: Статическая коллекция, которая растет бесконечно
                var processor = new DataProcessor($"Processor_{iteration}");
                _processors.Add(processor); // НИКОГДА не очищается!

                // Утечка 2: Кэш без политики вытеснения
                var data = new byte[1024 * 1024]; // 1 MB
                random.NextBytes(data);
                _cache.Add($"cache_item_{iteration}", data);

                // Утечка 3: Подписка на события, которая никогда не отписывается
                var subscriber = new DataSubscriber();
                _events.DataProcessed += subscriber.OnDataProcessed;

                // Утечка 4: Таймеры, которые никогда не освобождаются
                var timer = new Timer(_ =>
                {
                    // Делаем что-то бесполезное
                    var temp = new byte[1000];
                }, null, 1000, 1000);

                // Периодически показываем статус
                if (iteration % 100 == 0)
                {
                    Console.WriteLine($"Iteration {iteration}, Memory: {GC.GetTotalMemory(false) / 1024 / 1024} MB");
                    Console.WriteLine("Press 'q' to quit, any other key to continue...");

                    if (Console.KeyAvailable && Console.ReadKey(true).KeyChar == 'q')
                        break;
                }

                Thread.Sleep(100);
            }

            Console.WriteLine("Demo completed. Process will keep running for dump analysis.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }

    // Классы, участвующие в утечках
    public class DataProcessor
    {
        public string Name { get; }
        private byte[] _buffer = new byte[1024 * 512]; // 0.5 MB

        public DataProcessor(string name)
        {
            Name = name;
        }
    }

    public class CacheManager
    {
        private Dictionary<string, object> _cache = new Dictionary<string, object>();

        public void Add(string key, object value)
        {
            _cache[key] = value;
            // НЕТ механизма очистки старых записей!
        }

        public bool TryGet(string key, out object value)
        {
            return _cache.TryGetValue(key, out value);
        }
    }

    public class EventManager
    {
        public event Action<string> DataProcessed;

        public void ProcessData(string data)
        {
            DataProcessed?.Invoke(data);
        }
    }

    public class DataSubscriber
    {
        private byte[] _buffer = new byte[1024 * 256]; // 0.25 MB

        public void OnDataProcessed(string data)
        {
            // Какая-то обработка
        }
    }

    // Дополнительный класс для демонстрации сложных ссылок
    public class ComplexLeak
    {
        private static List<ComplexLeak> _instances = new List<ComplexLeak>();

        public string Id { get; }
        public byte[] LargeData { get; }
        public List<ComplexLeak> Children { get; } = new List<ComplexLeak>();

        public ComplexLeak(string id, int dataSize = 1024 * 1024)
        {
            Id = id;
            LargeData = new byte[dataSize];
            _instances.Add(this); // САМАЯ ОПАСНАЯ УТЕЧКА: статическая ссылка на себя!
        }

        public void AddChild(ComplexLeak child)
        {
            Children.Add(child);
        }
    }
}