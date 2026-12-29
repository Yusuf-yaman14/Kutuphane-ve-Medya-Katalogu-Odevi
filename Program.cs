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
            Console.InputEncoding = Encoding.UTF8;

            Kutuphane kutuphane = new Kutuphane();
            OrnekVerileriYukle(kutuphane);

            bool devam = true;
            while (devam)
            {
                MenuyuGoster();
                Console.Write("Seçiminiz: ");
                string? secim = Console.ReadLine();

                if (secim == null)
                {
                    break;
                }

                Console.WriteLine();

                try
                {
                    switch (secim.Trim())
                    {
                        case "1":
                            UyeEkleEkrani(kutuphane);
                            break;
                        case "2":
                            MateryalEkleEkrani(kutuphane);
                            break;
                        case "3":
                            TumunuListeleEkrani(kutuphane);
                            break;
                        case "4":
                            AraEkrani(kutuphane);
                            break;
                        case "5":
                            OduncVerEkrani(kutuphane);
                            break;
                        case "6":
                            IadeAlEkrani(kutuphane);
                            break;
                        case "7":
                            RaporEkrani(kutuphane);
                            break;
                        case "0":
                            devam = false;
                            Console.WriteLine("Programdan çıkılıyor. İyi günler!");
                            break;
                        default:
                            Console.WriteLine("Geçersiz seçim! Lütfen 0 ile 7 arasında bir değer girin.");
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    Console.WriteLine($"Hata: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
                }

                Console.WriteLine();
            }
        }

        private static void MenuyuGoster()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("       KÜTÜPHANE VE MEDYA KATALOĞU        ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Üye ekle");
            Console.WriteLine("2. Materyal ekle (Kitap / Dergi / DVD)");
            Console.WriteLine("3. Tümünü listele");
            Console.WriteLine("4. Ara (ad veya başlığa göre)");
            Console.WriteLine("5. Ödünç ver");
            Console.WriteLine("6. İade al");
            Console.WriteLine("7. Rapor (Gecikmiş ödünçler)");
            Console.WriteLine("0. Çıkış");
            Console.WriteLine("------------------------------------------");
        }

        private static void UyeEkleEkrani(Kutuphane kutuphane)
        {
            Console.WriteLine("--- Yeni Üye Ekle ---");
            string adSoyad = MetinOku("Ad Soyad: ");
            string telefon = MetinOku("Telefon: ");

            Uye yeniUye = new Uye(adSoyad, telefon);
            kutuphane.UyeEkle(yeniUye);

            Console.WriteLine($"Üye başarıyla eklendi: {yeniUye}");
        }

        private static void MateryalEkleEkrani(Kutuphane kutuphane)
        {
            Console.WriteLine("--- Yeni Materyal Ekle ---");
            Console.WriteLine("Tür seçin: 1. Kitap | 2. Dergi | 3. DVD");
            string tur = MetinOku("Tür (1-3): ");

            if (tur != "1" && tur != "2" && tur != "3")
            {
                throw new GecersizIslemException("Geçersiz materyal türü seçildi (1, 2 veya 3 olmalı).");
            }

            string baslik = MetinOku("Başlık: ");
            int yayinYili = SayiOku("Yayın Yılı: ");

            Materyal materyal;
            switch (tur)
            {
                case "1":
                    string yazar = MetinOku("Yazar: ");
                    int sayfaSayisi = SayiOku("Sayfa Sayısı: ");
                    materyal = new Kitap(baslik, yayinYili, yazar, sayfaSayisi);
                    break;
                case "2":
                    int sayiNo = SayiOku("Sayı No: ");
                    materyal = new Dergi(baslik, yayinYili, sayiNo);
                    break;
                default:
                    int sureDakika = SayiOku("Süre (dakika): ");
                    materyal = new Dvd(baslik, yayinYili, sureDakika);
                    break;
            }

            kutuphane.MateryalEkle(materyal);
            Console.WriteLine($"Materyal başarıyla eklendi: {materyal}");
        }

        private static void TumunuListeleEkrani(Kutuphane kutuphane)
        {
            Console.WriteLine("--- Üyeler ---");
            if (kutuphane.Uyeler.Count == 0)
            {
                Console.WriteLine("Kayıtlı üye bulunmuyor.");
            }
            else
            {
                foreach (Uye uye in kutuphane.Uyeler)
                {
                    Console.WriteLine(uye);
                }
            }

            Console.WriteLine("\n--- Materyaller ---");
            if (kutuphane.Materyaller.Count == 0)
            {
                Console.WriteLine("Kayıtlı materyal bulunmuyor.");
            }
            else
            {
                foreach (Materyal materyal in kutuphane.Materyaller)
                {
                    Console.WriteLine(materyal);
                }
            }
        }

        private static void AraEkrani(Kutuphane kutuphane)
        {
            Console.WriteLine("--- Arama ---");
            string metin = MetinOku("Aranacak kelime (ad, telefon, başlık veya yazar): ");

            List<IAranabilir> sonuclar = kutuphane.Ara(metin);
            if (sonuclar.Count == 0)
            {
                Console.WriteLine("Eşleşen kayıt bulunamadı.");
                return;
            }

            Console.WriteLine($"{sonuclar.Count} kayıt bulundu:");
            foreach (IAranabilir kayit in sonuclar)
            {
                Console.WriteLine(kayit);
            }
        }

        private static void OduncVerEkrani(Kutuphane kutuphane)
        {
            Console.WriteLine("--- Ödünç Ver ---");
            int materyalId = SayiOku("Materyal ID: ");
            int uyeId = SayiOku("Üye ID: ");

            kutuphane.OduncVer(materyalId, uyeId);
            Console.WriteLine("Materyal başarıyla ödünç verildi.");
        }

        private static void IadeAlEkrani(Kutuphane kutuphane)
        {
            Console.WriteLine("--- İade Al ---");
            int materyalId = SayiOku("İade edilecek Materyal ID: ");

            decimal ceza = kutuphane.IadeAl(materyalId);
            if (ceza > 0)
            {
                Console.WriteLine($"Materyal iade alındı. Gecikme cezası: {ceza} TL");
            }
            else
            {
                Console.WriteLine("Materyal zamanında iade alındı. Gecikme cezası yok (0 TL).");
            }
        }

        private static void RaporEkrani(Kutuphane kutuphane)
        {
            Console.WriteLine("--- Gecikmiş Ödünçler Raporu ---");
            List<Materyal> gecikmisler = kutuphane.GecikmisleriGetir();

            if (gecikmisler.Count == 0)
            {
                Console.WriteLine("Gecikmiş ödünç kaydı bulunmuyor.");
                return;
            }

            decimal toplamCeza = 0m;
            foreach (Materyal m in gecikmisler)
            {
                decimal ceza = m.GecikmeCezasi();
                toplamCeza += ceza;
                Console.WriteLine(
                    $"Tür: {m.GetType().Name} | Başlık: {m.Baslik} | Üye: {m.OduncAlan?.AdSoyad} | " +
                    $"Geciken Gün: {m.GecikenGunSayisi()} | Ceza: {ceza} TL");
            }

            Console.WriteLine($"------------------------------------------");
            Console.WriteLine($"Toplam gecikmiş materyal: {gecikmisler.Count} | Toplam ceza: {toplamCeza} TL");
        }

        private static string MetinOku(string etiket)
        {
            Console.Write(etiket);
            return Console.ReadLine() ?? string.Empty;
        }

        private static int SayiOku(string etiket)
        {
            Console.Write(etiket);
            string? giris = Console.ReadLine();
            if (!int.TryParse(giris, out int sayi))
            {
                throw new GecersizIslemException("Geçersiz sayı girişi! Lütfen tam sayı girin.");
            }

            return sayi;
        }

        private static void OrnekVerileriYukle(Kutuphane kutuphane)
        {
            Uye uye1 = new Uye("Ahmet Yılmaz", "0555 111 22 33");
            Uye uye2 = new Uye("Ayşe Demir", "0555 444 55 66");
            Uye uye3 = new Uye("Mehmet Kaya", "0555 777 88 99");
            kutuphane.UyeEkle(uye1);
            kutuphane.UyeEkle(uye2);
            kutuphane.UyeEkle(uye3);

            Materyal kitap1 = new Kitap("Kürk Mantolu Madonna", 1943, "Sabahattin Ali", 160);
            Materyal kitap2 = new Kitap("Suç ve Ceza", 1866, "Fyodor Dostoyevski", 687);
            Materyal dergi1 = new Dergi("Bilim ve Teknik", 2026, 701);
            Materyal dergi2 = new Dergi("National Geographic", 2025, 245);
            Materyal dvd1 = new Dvd("Interstellar", 2014, 169);
            Materyal dvd2 = new Dvd("Inception", 2010, 148);

            kutuphane.MateryalEkle(kitap1);
            kutuphane.MateryalEkle(kitap2);
            kutuphane.MateryalEkle(dergi1);
            kutuphane.MateryalEkle(dergi2);
            kutuphane.MateryalEkle(dvd1);
            kutuphane.MateryalEkle(dvd2);

            // Raporu test etmek için geçmiş tarihli (gecikmiş) ve güncel örnek ödünçler
            kutuphane.OduncVer(kitap1.Id, uye1.Id, DateTime.Now.AddDays(-20)); // 15 gün süre -> 5 gün gecikmiş (25 TL)
            kutuphane.OduncVer(dvd1.Id, uye2.Id, DateTime.Now.AddDays(-10));   // 3 gün süre -> 7 gün gecikmiş (35 TL)
            kutuphane.OduncVer(dergi1.Id, uye3.Id, DateTime.Now.AddDays(-2));  // 7 gün süre -> gecikmemiş
        }
    }
}
