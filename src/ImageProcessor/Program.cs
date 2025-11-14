// Program.cs
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Running;
using ImageProcessingApp.Benchmarks;

namespace ImageProcessingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Image Processing App - Running Benchmarks ===");

            // Run the BenchmarkDotNet benchmarks for image processing
            var summary = BenchmarkRunner.Run<ImageProcessingBenchmarks>();

            Console.WriteLine("Benchmarks finished.");
        }
    }
}