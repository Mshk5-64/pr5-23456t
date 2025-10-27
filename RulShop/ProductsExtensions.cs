using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace RulShop
{
    public partial class Products
    {
        public BitmapImage DisplayImage
        {
            get
            {
                try
                {
                    if (!string.IsNullOrEmpty(ImageUrl) && File.Exists(ImageUrl))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(ImageUrl, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        return bitmap;
                    }
                }
                catch
                {
                    // Если ошибка - вернем изображение по умолчанию
                }

                // Возвращаем изображение по умолчанию
                return new BitmapImage(new Uri("pack://application:,,,/Resources/no-image.png"));
            }
        }

        public bool HasValidImage
        {
            get
            {
                return !string.IsNullOrEmpty(ImageUrl) && File.Exists(ImageUrl);
            }
        }
    }
}