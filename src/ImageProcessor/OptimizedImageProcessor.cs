using ImageProcessingApp;
using System.Buffers;
using System.Numerics;
using System.Text;

public class OptimizedImageProcessor
{
    private readonly object _lock1 = new object();
    private readonly object _lock2 = new object();
    private readonly ArrayPool<byte> _arrayPool = ArrayPool<byte>.Shared;

    // Решение 1: Устранение boxing'а
    public void ApplyBrightnessOptimized(Image image, float factor)
    {
        // Используем spans для избежания bounds checking
        Span<byte> data = image.Data;

        for (int i = 0; i < data.Length; i++)
        {
            // Явное преобразование типов без boxing
            int temp = (int)(data[i] * factor);
            data[i] = (byte)Math.Clamp(temp, 0, 255);
        }
    }

    // Решение 2: StringBuilder вместо конкатенации
    public string GenerateImageInfoOptimized(Image image)
    {
        var sb = new StringBuilder(32000); // Предварительное выделение
        Span<byte> data = image.Data.AsSpan(0, Math.Min(1000, image.Data.Length));

        for (int i = 0; i < data.Length; i++)
        {
            sb.Append("Pixel at ")
              .Append(i)
              .Append(": ")
              .Append(data[i])
              .Append('\n');
        }
        return sb.ToString();
    }

    // Решение 3: Устранение дедлока с помощью timeout'ов
    public async Task<bool> ProcessWithoutDeadlockAsync()
    {
        var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        try
        {
            using var semaphore1 = new SemaphoreSlim(1, 1);
            using var semaphore2 = new SemaphoreSlim(1, 1);

            var task1 = AcquireAndProcessAsync(semaphore1, semaphore2, cts.Token);
            var task2 = AcquireAndProcessAsync(semaphore2, semaphore1, cts.Token);

            await Task.WhenAll(task1, task2);
            return true;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation timeout - potential deadlock avoided");
            return false;
        }
    }

    private async Task AcquireAndProcessAsync(SemaphoreSlim first, SemaphoreSlim second, CancellationToken token)
    {
        await first.WaitAsync(token);
        try
        {
            await Task.Delay(100, token);
            await second.WaitAsync(token);
            try
            {
                // Работа с ресурсами
                await Task.Delay(50, token);
            }
            finally
            {
                second.Release();
            }
        }
        finally
        {
            first.Release();
        }
    }

    // Решение 4: Оптимизация работы с памятью
    public void ProcessPixelsOptimized(Image image)
    {
        // Используем stackalloc для избежания аллокаций в куче
        Span<PixelInfo> processed = stackalloc PixelInfo[image.Width];

        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                int index = (y * image.Width + x) * 4;
                ref var pixelInfo = ref processed[x]; // Работа по ссылке

                pixelInfo.X = x;
                pixelInfo.Y = y;
                pixelInfo.R = image.Data[index];
                pixelInfo.G = image.Data[index + 1];
                pixelInfo.B = image.Data[index + 2];
                pixelInfo.A = image.Data[index + 3];
            }

            // Обработка строки пикселей
            ProcessPixelRow(processed);
        }
    }

    private void ProcessPixelRow(Span<PixelInfo> pixelRow)
    {
        // Быстрая обработка строки
        foreach (ref var pixel in pixelRow)
        {
            // In-place обработка
            pixel.R = (byte)(pixel.R * 1.1f);
        }
    }

    // Решение 5: Векторизация с помощью System.Numerics
    public unsafe void ApplyContrastOptimized(Image image, float contrast)
    {
        if (!Vector.IsHardwareAccelerated)
        {
            ApplyContrastFallback(image, contrast);
            return;
        }

        int vectorSize = Vector<byte>.Count;
        int elements = image.Data.Length;

        fixed (byte* ptr = image.Data)
        {
            byte* current = ptr;
            int i = 0;

            // Обработка векторами
            for (; i <= elements - vectorSize; i += vectorSize, current += vectorSize)
            {
                var vector = new Vector<byte>((byte)current);
                var floatVector = Vector.ConvertToSingle((Vector<int>)vector);

                // Векторизованные вычисления
                floatVector = ((floatVector / 255.0f - new Vector<float>(0.5f)) *
                             new Vector<float>(contrast) + new Vector<float>(0.5f)) * 255.0f;

                // Clamp и конвертация обратно
                floatVector = Vector.Min(Vector.Max(floatVector, Vector<float>.Zero), new Vector<float>(255.0f));
                var resultVector = Vector.ConvertToInt32(floatVector);

                // Сохранение результата
                for (int j = 0; j < vectorSize; j++)
                {
                    current[j] = (byte)Math.Clamp(resultVector[j], 0, 255);
                }
            }

            // Обработка оставшихся элементов
            for (; i < elements; i++)
            {
                float pixel = ptr[i];
                pixel = ((pixel / 255.0f - 0.5f) * contrast + 0.5f) * 255.0f;
                ptr[i] = (byte)Math.Clamp(pixel, 0, 255);
            }
        }
    }

    private void ApplyContrastFallback(Image image, float contrast)
    {
        // Fallback для платформ без SIMD
        for (int i = 0; i < image.Data.Length; i++)
        {
            float pixel = image.Data[i];
            pixel = ((pixel / 255.0f - 0.5f) * contrast + 0.5f) * 255.0f;
            image.Data[i] = (byte)Math.Clamp(pixel, 0, 255);
        }
    }

    public async Task ProcessImageOptimizedAsync(Image image)
    {
        // Параллельная обработка разных операций
        var brightnessTask = Task.Run(() => ApplyBrightnessOptimized(image, 1.2f));
        var contrastTask = Task.Run(() => ApplyContrastOptimized(image, 1.5f));

        await Task.WhenAll(brightnessTask, contrastTask);

        var info = GenerateImageInfoOptimized(image);
        ProcessPixelsOptimized(image);

        await ProcessWithoutDeadlockAsync();
    }
}
