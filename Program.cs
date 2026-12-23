using System;
using System.Text;
using KutuphaneKatalogu.Modeller;

namespace KutuphaneKatalogu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Kütüphane ve Medya Kataloğu ===");
            Console.WriteLine($"Varsayılan materyal durumu: {MateryalDurumu.Rafta}");
            Console.WriteLine("Temel proje yapısı başarıyla başlatıldı.");
        }
    }
}
