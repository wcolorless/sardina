using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace Sardina.Core
{
    public class ImageHelper
    {
        public static ImageSource SetImage(string path, int width = 30, int height = 30)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            var basePath = Directory.GetCurrentDirectory();
            bitmap.UriSource = new Uri(Path.Combine(basePath, path), UriKind.Relative);

            // Ключевые настройки для улучшения качества
            bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.DecodePixelWidth = width;  
            bitmap.DecodePixelHeight = height;

            


            bitmap.EndInit();
            return bitmap;
        }
    }
}
