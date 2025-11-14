using System;
using System.Diagnostics;
using System.Numerics;

namespace SimpleSimdDemo
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Простая демонстрация SIMD ===");
            Console.WriteLine($"SIMD поддерживается: {Vector.IsHardwareAccelerated}");
            Console.WriteLine($"Размер вектора int: {Vector<int>.Count} элементов");
            Console.WriteLine($"Размер вектора float: {Vector<float>.Count} элементов");

            // Создаем тестовые данные
            const int size = 1000000;
            var array1 = new float[size];
            var array2 = new float[size];
            var resultScalar = new float[size];
            var resultVector = new float[size];

            // Заполняем массивы тестовыми данными
            var random = new Random(42);
            for (int i = 0; i < size; i++)
            {
                array1[i] = (float)(random.NextDouble() * 100);
                array2[i] = (float)(random.NextDouble() * 100);
            }

            // Тестируем скалярное сложение
            var stopwatch = Stopwatch.StartNew();
            AddArraysScalar(array1, array2, resultScalar);
            var scalarTime = stopwatch.ElapsedMilliseconds;

            // Тестируем векторное сложение
            stopwatch.Restart();
            AddArraysVector(array1, array2, resultVector);
            var vectorTime = stopwatch.ElapsedMilliseconds;

            // Проверяем корректность
            bool isCorrect = true;
            for (int i = 0; i < size; i++)
            {
                if (Math.Abs(resultScalar[i] - resultVector[i]) > 0.001f)
                {
                    isCorrect = false;
                    break;
                }
            }

            // Выводим результаты
            Console.WriteLine($"\nРезультаты для массива из {size:N0} элементов:");
            Console.WriteLine($"Скалярный метод: {scalarTime} мс");
            Console.WriteLine($"Векторный метод: {vectorTime} мс");
            Console.WriteLine($"Ускорение: {(double)scalarTime / vectorTime:F2}x");
            Console.WriteLine($"Результаты корректны: {isCorrect}");

            // Демонстрация умножения на скаляр
            TestScalarMultiplication();
        }

        // Обычное скалярное сложение массивов
        static void AddArraysScalar(float[] a, float[] b, float[] result)
        {
            for (int i = 0; i < a.Length; i++)
            {
                result[i] = a[i] + b[i];
            }
        }

        // Векторное сложение массивов с использованием SIMD
        static void AddArraysVector(float[] a, float[] b, float[] result)
        {
            // Если SIMD не поддерживается, используем скалярную версию
            if (!Vector.IsHardwareAccelerated)
            {
                AddArraysScalar(a, b, result);
                return;
            }

            int vectorSize = Vector<float>.Count;
            int i = 0;

            // Обрабатываем основную часть массива векторами
            for (; i <= a.Length - vectorSize; i += vectorSize)
            {
                // Загружаем векторы из массивов
                var vecA = new Vector<float>(a, i);
                var vecB = new Vector<float>(b, i);

                // Складываем векторы (одна операция для всех элементов!)
                var vecResult = vecA + vecB;

                // Сохраняем результат
                vecResult.CopyTo(result, i);
            }

            // Обрабатываем оставшиеся элементы обычным способом
            for (; i < a.Length; i++)
            {
                result[i] = a[i] + b[i];
            }
        }

        // Демонстрация умножения массива на скаляр
        static void TestScalarMultiplication()
        {
            Console.WriteLine("\n--- Умножение массива на скаляр ---");

            const int size = 80000000;
            var array = new float[size];
            var resultScalar = new float[size];
            var resultVector = new float[size];

            // Заполняем массив
            var random = new Random(42);
            for (int i = 0; i < size; i++)
            {
                array[i] = (float)random.NextDouble() * 50;
            }

            float multiplier = 2.5f;

            // Скалярное умножение
            var stopwatch = Stopwatch.StartNew();
            for (int i = 0; i < array.Length; i++)
            {
                resultScalar[i] = array[i] * multiplier;
            }
            var scalarTime = stopwatch.ElapsedMilliseconds;

            // Векторное умножение
            stopwatch.Restart();
            MultiplyByScalarVector(array, resultVector, multiplier);
            var vectorTime = stopwatch.ElapsedMilliseconds;

            Console.WriteLine($"Скалярное умножение: {scalarTime} мс");
            Console.WriteLine($"Векторное умножение: {vectorTime} мс");
            Console.WriteLine($"Ускорение: {(double)scalarTime / vectorTime:F2}x");
        }

        static void MultiplyByScalarVector(float[] array, float[] result, float multiplier)
        {
            if (!Vector.IsHardwareAccelerated)
            {
                for (int j = 0; j < array.Length; j++)
                {
                    result[j] = array[j] * multiplier;
                }
                return;
            }

            int vectorSize = Vector<float>.Count;
            var multiplierVector = new Vector<float>(multiplier);
            int i = 0;

            for (; i <= array.Length - vectorSize; i += vectorSize)
            {
                var vec = new Vector<float>(array, i);
                var resultVec = vec * multiplierVector;
                resultVec.CopyTo(result, i);
            }

            for (; i < array.Length; i++)
            {
                result[i] = array[i] * multiplier;
            }
        }
    }
}