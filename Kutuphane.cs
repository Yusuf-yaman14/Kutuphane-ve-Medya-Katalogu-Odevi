using System;
using System.Collections.Generic;
using System.Linq;

namespace KutuphaneKatalogu
{
    public class Kutuphane
    {
        private const int MaksimumOduncSayisi = 3;

        private readonly List<Uye> _uyeler = new List<Uye>();
        private readonly List<Materyal> _materyaller = new List<Materyal>();

        public IReadOnlyList<Uye> Uyeler => _uyeler.AsReadOnly();
        public IReadOnlyList<Materyal> Materyaller => _materyaller.AsReadOnly();

        public void UyeEkle(Uye uye)
        {
            if (uye == null)
            {
                throw new GecersizIslemException("Eklenecek üye boş olamaz.");
            }

            _uyeler.Add(uye);
        }

        public void MateryalEkle(Materyal materyal)
        {
            if (materyal == null)
            {
                throw new GecersizIslemException("Eklenecek materyal boş olamaz.");
            }

            _materyaller.Add(materyal);
        }

        public List<IAranabilir> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new GecersizIslemException("Arama metni boş olamaz.");
            }

            List<IAranabilir> sonuclar = new List<IAranabilir>();

            foreach (Uye uye in _uyeler)
            {
                if (uye.Eslesir(metin))
                {
                    sonuclar.Add(uye);
                }
            }

            foreach (Materyal materyal in _materyaller)
            {
                if (materyal.Eslesir(metin))
                {
                    sonuclar.Add(materyal);
                }
            }

            return sonuclar;
        }

        public void OduncVer(int materyalId, int uyeId, DateTime? oduncTarihi = null)
        {
            Materyal materyal = MateryalBul(materyalId);
            Uye uye = UyeBul(uyeId);

            if (materyal.Durum != MateryalDurumu.Rafta)
            {
                throw new GecersizIslemException($"'{materyal.Baslik}' şu anda rafta değil, ödünç verilemez.");
            }

            if (uye.ElindekiMateryaller.Count >= MaksimumOduncSayisi)
            {
                throw new GecersizIslemException($"{uye.AdSoyad} aynı anda en fazla {MaksimumOduncSayisi} materyal alabilir.");
            }

            if (uye.ElindekiMateryaller.Any(m => m.GeciktiMi()))
            {
                throw new GecersizIslemException($"{uye.AdSoyad} elinde gecikmiş materyal bulunduğu için yeni materyal alamaz.");
            }

            DateTime tarih = oduncTarihi ?? DateTime.Now;
            if (tarih.Date > DateTime.Now.Date)
            {
                throw new GecersizIslemException("Ödünç tarihi gelecekte olamaz.");
            }

            materyal.OduncVerildiOlarakIsaretle(uye, tarih);
            uye.MateryalEkle(materyal);
        }

        public decimal IadeAl(int materyalId)
        {
            Materyal materyal = MateryalBul(materyalId);

            if (materyal.Durum != MateryalDurumu.OduncVerildi)
            {
                throw new GecersizIslemException($"'{materyal.Baslik}' zaten rafta, iade alınamaz.");
            }

            decimal ceza = materyal.GecikmeCezasi();
            materyal.OduncAlan?.MateryalCikar(materyal);
            materyal.RaftaOlarakIsaretle();

            return ceza;
        }

        public List<Materyal> GecikmisleriGetir()
        {
            return _materyaller.Where(m => m.GeciktiMi()).ToList();
        }

        private Uye UyeBul(int uyeId)
        {
            Uye? uye = _uyeler.FirstOrDefault(u => u.Id == uyeId);
            if (uye == null)
            {
                throw new GecersizIslemException($"ID'si {uyeId} olan üye bulunamadı.");
            }

            return uye;
        }

        private Materyal MateryalBul(int materyalId)
        {
            Materyal? materyal = _materyaller.FirstOrDefault(m => m.Id == materyalId);
            if (materyal == null)
            {
                throw new GecersizIslemException($"ID'si {materyalId} olan materyal bulunamadı.");
            }

            return materyal;
        }
    }
}
