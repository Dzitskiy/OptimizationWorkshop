using System;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using ImageProcessingApp;

namespace ImageProcessingApp.Benchmarks
{
    [MemoryDiagnoser]
    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByMethod)]
    public class ImageProcessingBenchmarks
    {
        // Square image sizes used for the workloadbCGHFDM JIB,RE 
        [Params(1024)]
        public int Size { get; set; }

        private Image _image = null!;
        private byte[] _originalData = null!;
        private ImageProcessor _baseline = null!;
        private OptimizedImageProcessor _opt = null!;

        // Sink to avoid dead-code elimination for string-producing benchmarks
        private string _info = string.Empty;

        [GlobalSetup]
        public void GlobalSetup()
        {
            _baseline = new ImageProcessor();
            _opt = new OptimizedImageProcessor();

            int length = Size * Size * 4;
            _originalData = new byte[length];
            var rnd = new Random(42);
            rnd.NextBytes(_originalData);
        }

        [IterationSetup]
        public void IterationSetup()
        {
            // Create a fresh image per iteration and copy original data to avoid cross-run pollution
            _image = new Image(Size, Size);
            Array.Copy(_originalData, 0, _image.Data, 0, _originalData.Length);
        }

        // Brightness
        [Benchmark(Baseline = true, Description = "ApplyBrightness - Baseline")]
        public void ApplyBrightness_Baseline()
        {
            _baseline.ApplyBrightness(_image, 1.2f);
        }

        [Benchmark(Description = "ApplyBrightness - Optimized")]
        public void ApplyBrightness_Optimized()
        {
            _opt.ApplyBrightnessOptimized(_image, 1.2f);
        }

        // Contrast
        [Benchmark(Baseline = true, Description = "ApplyContrast - Baseline")]
        public void ApplyContrast_Baseline()
        {
            _baseline.ApplyContrast(_image, 1.5f);
        }

        [Benchmark(Description = "ApplyContrast - Optimized")]
        public void ApplyContrast_Optimized()
        {
            _opt.ApplyContrastOptimized(_image, 1.5f);
        }

        // ProcessPixels
        [Benchmark(Baseline = true, Description = "ProcessPixels - Baseline")]
        public void ProcessPixels_Baseline()
        {
            _baseline.ProcessPixels(_image);
        }

        [Benchmark(Description = "ProcessPixels - Optimized")]
        public void ProcessPixels_Optimized()
        {
            _opt.ProcessPixelsOptimized(_image);
        }

        // GenerateImageInfo
        [Benchmark(Baseline = true, Description = "GenerateImageInfo - Baseline")]
        public void GenerateImageInfo_Baseline()
        {
            _info = _baseline.GenerateImageInfo(_image);
        }

        [Benchmark(Description = "GenerateImageInfo - Optimized")]
        public void GenerateImageInfo_Optimized()
        {
            _info = _opt.GenerateImageInfoOptimized(_image);
        }

        // ProcessImage async methods
        [Benchmark(Baseline = true, Description = "ProcessImageAsync - Baseline")]
        public async Task ProcessImageAsync_Baseline()
        {
            await _baseline.ProcessImageAsync(_image);
        }

        [Benchmark(Description = "ProcessImageOptimizedAsync - Optimized")]
        public async Task ProcessImageOptimizedAsync_Optimized()
        {
            await _opt.ProcessImageOptimizedAsync(_image);
        }
    }
}
