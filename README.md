# Ödev 2: Kütüphane ve Medya Kataloğu

C# Nesne Yönelimli Programlama dersi dönem ödevi kapsamında geliştirilmiş konsol tabanlı **Kütüphane ve Medya Kataloğu** uygulamasıdır. Kitap, dergi ve DVD materyallerinin kataloglanması, üye yönetimi, ödünç verme / iade alma işlemleri ve gecikme cezası raporlaması bellek üzerinde (`List<T>`) yönetilir.

## Grup Üyeleri

| Ad Soyad | Öğrenci Numarası | GitHub Kullanıcı Adı | Sorumlu Olduğu Kısımlar |
| --- | --- | --- | --- |
| *(Ad Soyad)* | *(Numara)* | *@kullaniciadi* | Tüm proje (bireysel) veya görev dağılımı |

## Çalıştırma Adımları

Projeyi çalıştırmak için **.NET 8 veya üstü** SDK kurulu olmalıdır.

1. Depoyu klonlayın veya proje klasörüne girin:
   ```bash
   cd <proje-klasoru>
   ```
2. Terminal üzerinden projeyi çalıştırın:
   ```bash
   dotnet run
   ```
   *(Alternatif olarak `KutuphaneKatalogu.csproj` dosyasını Visual Studio ile açıp **Ctrl + F5** ile başlatabilirsiniz.)*

## Sınıflar ve Yapı

- **`IAranabilir.cs`**: `bool Eslesir(string metin)` metodunu tanımlayan arama arayüzü. Hem `Materyal` hem `Uye` tarafından uygulanır.
- **`GecersizIslemException.cs`**: İş kuralları ihlal edildiğinde fırlatılan özel hata sınıfı.
- **`MateryalDurumu.cs`**: Materyallerin durumunu tutan enum (`Rafta`, `OduncVerildi`).
- **`Uye.cs`**: Üye bilgilerini (`Id`, `AdSoyad`, `Telefon`) ve elindeki materyalleri (`IReadOnlyList<Materyal>`) kapsülleme ile yöneten sınıf.
- **`Materyal.cs`**: Tüm medya türlerinin türediği soyut (`abstract`) temel sınıf. Otomatik artan `Id`, `OduncSuresiGun()`, `IadeTarihi`, `GeciktiMi()`, `GecikenGunSayisi()`, günlük 5 TL üzerinden `GecikmeCezasi()` ve `ToString()` içerir.
- **`Kitap.cs`**: `Materyal` alt sınıfı. `Yazar` ve `SayfaSayisi` alanlarını içerir; ödünç süresi 15 gündür (500 sayfadan uzunsa 21 gün).
- **`Dergi.cs`**: `Materyal` alt sınıfı. `SayiNo` alanını içerir; ödünç süresi 7 gündür.
- **`Dvd.cs`**: `Materyal` alt sınıfı. `SureDakika` alanını içerir; ödünç süresi 3 gündür.
- **`Kutuphane.cs`**: Üye ve materyal listelerini yöneten servis sınıfı. `UyeEkle`, `MateryalEkle`, `Ara`, `OduncVer`, `IadeAl` ve `GecikmisleriGetir` metotları ile tüm iş kurallarını uygular.
- **`Program.cs`**: Yalnızca 0–7 arası konsol menüsünü, `try-catch` hata yakalamasını ve başlangıç örnek verilerini içerir.

## Uygulanan İş Kuralları

- Başlık, yazar, üye adı ve telefon boş bırakılamaz; yayın yılı gelecekte olamaz.
- Rafta olmayan materyal ödünç verilemez; ödünçte olmayan materyal iade alınamaz.
- Bir üye aynı anda en fazla **3** materyal alabilir.
- Elinde gecikmiş materyal bulunan üye yeni materyal alamaz.
- Olmayan ID veya hatalı sayısal girişlerde program çökmez, anlaşılır hata mesajı gösterir.
