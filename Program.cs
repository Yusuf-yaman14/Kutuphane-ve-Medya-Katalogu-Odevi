using System;
using System.Collections.Generic;
using System.Text;

namespace KutuphaneKatalogu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Kütüphane ve Medya Kataloğu ===\n");

            List<Materyal> materyaller = new List<Materyal>
            {
                new Kitap("Kürk Mantolu Madonna", 1943, "Sabahattin Ali", 160),
                new Kitap("Suç ve Ceza", 1866, "Fyodor Dostoyevski", 687),
                new Dergi("Bilim ve Teknik", 2026, 701),
                new Dvd("Interstellar", 2014, 169)
            };

            foreach (Materyal materyal in materyaller)
            {
                Console.WriteLine(materyal);
            }
        }
    }
}
