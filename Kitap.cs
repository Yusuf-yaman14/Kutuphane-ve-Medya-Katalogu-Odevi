using System;

namespace KutuphaneKatalogu
{
    public class Kitap : Materyal
    {
        private string _yazar = string.Empty;
        private int _sayfaSayisi;

        public string Yazar
        {
            get => _yazar;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Kitap yazarı boş olamaz.");
                }

                _yazar = value.Trim();
            }
        }

        public int SayfaSayisi
        {
            get => _sayfaSayisi;
            set
            {
                if (value <= 0)
                {
                    throw new GecersizIslemException("Sayfa sayısı sıfırdan büyük olmalıdır.");
                }

                _sayfaSayisi = value;
            }
        }

        public Kitap(string baslik, int yayinYili, string yazar, int sayfaSayisi)
            : base(baslik, yayinYili)
        {
            Yazar = yazar;
            SayfaSayisi = sayfaSayisi;
        }

        public override int OduncSuresiGun()
        {
            return _sayfaSayisi > 500 ? 21 : 15;
        }

        public override bool Eslesir(string metin)
        {
            if (base.Eslesir(metin))
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            return _yazar.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Yazar: {_yazar} | Sayfa: {_sayfaSayisi} | Süre: {OduncSuresiGun()} gün";
        }
    }
}
