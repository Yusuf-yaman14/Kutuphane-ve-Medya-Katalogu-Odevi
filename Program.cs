using System;
using System.Text;

namespace KutuphaneKatalogu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Kütüphane ve Medya Kataloğu ===");

            Uye ornekUye = new Uye("Ahmet Yılmaz", "0555 111 22 33");
            Console.WriteLine(ornekUye);
            Console.WriteLine($"'ahmet' araması eşleşti mi: {ornekUye.Eslesir("ahmet")}");
            Console.WriteLine($"Varsayılan materyal durumu: {MateryalDurumu.Rafta}");
        }
    }
}
