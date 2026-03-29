using OCR.WindowMediaOcr.Library.Helpers;
using System.Drawing;

namespace OCR.WindowMediaOcr.Library
{
    public class Extract
    {
        public static void Main(string[] args)
        {
            string path = "";
            ExtractText(path);
        }
        public static string ExtractText(string path)
        {
            Bitmap bitmap = new Bitmap(path);
            return ImageMethods.ExtractText(bitmap, null).Result;
        }
    }
}
