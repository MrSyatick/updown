using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace HizGostergesi
{
    public static class IconGenerator
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        extern static bool DestroyIcon(IntPtr handle);

        public static Icon CreateSpeedIcon(string downloadText, string uploadText)
        {
            // Genelde tray ikonları 16x16 olur fakat modern Windows ölçeklendirme nedeniyle 32x32 daha sağlıklı görünebilir
            using (Bitmap bitmap = new Bitmap(16, 16))
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);

                // Daha okunabilir font seçimi
                using (Font font = new Font("Tahoma", 6.5f, FontStyle.Regular))
                using (SolidBrush textBrushDown = new SolidBrush(Color.Lime))      // İndirme yeşil
                using (SolidBrush textBrushUp = new SolidBrush(Color.OrangeRed))   // Yükleme Kırmızımsı Turuncu
                {
                    // Şeffaflıkta okunabilmesi için çok hafif arka plan eklenebilir ama şimdilik sistem temasında okunmalıdır.
                    
                    // Üste indirme, alta yükleme sığdırma (veya ok yönleri vs. eklenebilir, fakat yer dar olduğu için küçük metin uygun)
                    // Örn: "12 M"
                    //      "1 M"
                    g.DrawString(downloadText, font, textBrushDown, new PointF(-1, -1)); // İndirme üstte
                    g.DrawString(uploadText, font, textBrushUp, new PointF(-1, 7));      // Yükleme altta
                }

                IntPtr hIcon = bitmap.GetHicon();
                Icon finalIcon = Icon.FromHandle(hIcon);

                return (Icon)finalIcon.Clone();

                // Not: HIcon'un gerçekte destroy edilmesi bellek sızıntısını önler fakat Icon.FromHandle doğrudan bağlı olabilir
                // Bu yüzden .Clone() alıp orijinali serbest bırakıyoruz. (GC veya DestroyIcon ile)
            }
        }
    }
}
