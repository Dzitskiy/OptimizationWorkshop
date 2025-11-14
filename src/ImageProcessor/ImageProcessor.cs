// ImageProcessor.cs
namespace ImageProcessingApp
{
    public class ImageProcessor
    {
        private readonly object _lock1 = new object();
        private readonly object _lock2 = new object();

        // Проблема 1: Неэффективный алгоритм с boxing'ом
        public void ApplyBrightness(Image image, float factor)
        {
            for (int i = 0; i < image.Data.Length; i++)
            {
                // Boxing происходит здесь из-за умножения byte на float
                float temp = image.Data[i] * factor;
                image.Data[i] = (byte)Math.Min(255, Math.Max(0, temp));
            }
        }

        // Проблема 2: Избыточные аллокации строк
        public string GenerateImageInfo(Image image)
        {
            string info = "";
            for (int i = 0; i < 1000; i++)
            {
                info += $"Pixel at {i}: {image.Data[i]}\n"; // Конкатенация строк
            }
            return info;
        }

        // Проблема 3: Дедлок
        public void CauseDeadlock()
        {
            var task1 = Task.Run(() =>
            {
                lock (_lock1)
                {
                    Thread.Sleep(100);
                    lock (_lock2) // Будет ждать, пока task2 освободит _lock2
                    {
                        Console.WriteLine("Task1 completed");
                    }
                }
            });

            var task2 = Task.Run(() =>
            {
                lock (_lock2)
                {
                    Thread.Sleep(100);
                    lock (_lock1) // Будет ждать, пока task1 освободит _lock1
                    {
                        Console.WriteLine("Task2 completed");
                    }
                }
            });

            Task.WaitAll(task1, task2);
        }

        // Проблема 4: Неоптимальная работа с памятью
        public void ProcessPixels(Image image)
        {
            var processed = new List<PixelInfo>(); // Избыточные аллокации

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    int index = (y * image.Width + x) * 4;
                    var pixelInfo = new PixelInfo() // Аллокация в цикле
                    {
                        X = x,
                        Y = y,
                        R = image.Data[index],
                        G = image.Data[index + 1],
                        B = image.Data[index + 2],
                        A = image.Data[index + 3]
                    };
                    processed.Add(pixelInfo);
                }
            }
        }

        // Проблема 5: Отсутствие векторизации
        public void ApplyContrast(Image image, float contrast)
        {
            for (int i = 0; i < image.Data.Length; i++)
            {
                // Последовательная обработка каждого байта
                float pixel = image.Data[i];
                pixel = ((pixel / 255.0f - 0.5f) * contrast + 0.5f) * 255.0f;
                image.Data[i] = (byte)Math.Min(255, Math.Max(0, pixel));
            }
        }

        public async Task ProcessImageAsync(Image image)
        {
            // Симуляция различных операций
            ApplyBrightness(image, 1.2f);
            var info = GenerateImageInfo(image);
            ProcessPixels(image);
            ApplyContrast(image, 1.5f);

            await Task.Delay(100); // Симуляция асинхронной работы
        }
    }
}