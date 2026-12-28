using System;
using System.Text;

namespace KutuphaneKatalogu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== Kütüphane Servisi Testi ===\n");

            Kutuphane kutuphane = new Kutuphane();

            Uye uye1 = new Uye("Ahmet Yılmaz", "0555 111 22 33");
            Uye uye2 = new Uye("Ayşe Demir", "0555 444 55 66");
            kutuphane.UyeEkle(uye1);
            kutuphane.UyeEkle(uye2);

            Materyal kitap1 = new Kitap("Kürk Mantolu Madonna", 1943, "Sabahattin Ali", 160);
            Materyal dergi1 = new Dergi("Bilim ve Teknik", 2026, 701);
            Materyal dvd1 = new Dvd("Interstellar", 2014, 169);
            kutuphane.MateryalEkle(kitap1);
            kutuphane.MateryalEkle(dergi1);
            kutuphane.MateryalEkle(dvd1);

            // Normal ödünç ve geçmiş tarihli (gecikmiş) ödünç testi
            kutuphane.OduncVer(kitap1.Id, uye1.Id);
            kutuphane.OduncVer(dvd1.Id, uye2.Id, DateTime.Now.AddDays(-10));

            Console.WriteLine("--- Tüm Materyaller ---");
            foreach (Materyal m in kutuphane.Materyaller)
            {
                Console.WriteLine(m);
            }

            Console.WriteLine("\n--- Gecikmiş Ödünçler ---");
            foreach (Materyal g in kutuphane.GecikmisleriGetir())
            {
                Console.WriteLine($"{g.GetType().Name} | {g.Baslik} | Üye: {g.OduncAlan?.AdSoyad} | Gecikme: {g.GecikenGunSayisi()} gün | Ceza: {g.GecikmeCezasi()} TL");
            }

            decimal ceza = kutuphane.IadeAl(dvd1.Id);
            Console.WriteLine($"\n'{dvd1.Baslik}' iade alındı. Hesaplanan ceza: {ceza} TL");
        }
    }
}
