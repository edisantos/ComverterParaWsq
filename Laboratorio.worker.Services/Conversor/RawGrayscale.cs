using SixLabors.ImageSharp.PixelFormats;
using Image = SixLabors.ImageSharp.Image;

namespace Laboratorio.worker.Services.Conversor
{
    public class RawGrayscale
    {
        public static byte[] PngToRawGrayscale(byte[] pngBytes,out int width,out int height)
        {
            using var image = Image.Load<L8>(pngBytes);

            width = image.Width;
            height = image.Height;

            byte[] raw = new byte[width * height];

            image.CopyPixelDataTo(raw);

            return raw;
        }
    }
}
