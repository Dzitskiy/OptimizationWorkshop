// Image.cs
namespace ImageProcessingApp
{
    public class Image
    {
        public byte[] Data { get; }
        public int Width { get; }
        public int Height { get; }

        public Image(int width, int height)
        {
            Width = width;
            Height = height;
            Data = new byte[width * height * 4]; // RGBA
            var rnd = new Random();
            rnd.NextBytes(Data); // Заполняем случайными данными
        }
    }
}