using System;

namespace KutuphaneKatalogu
{
    public abstract class Materyal : IAranabilir
    {
        private static int _sonId = 0;
        private const decimal GunlukGecikmeCezasi = 5m;

        private readonly int _id;
        private string _baslik = string.Empty;
        private int _yayinYili;
        private MateryalDurumu _durum;
        private Uye? _oduncAlan;
        private DateTime? _oduncTarihi;

        public int Id => _id;

        public string Baslik
        {
            get => _baslik;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Materyal başlığı boş olamaz.");
                }

                _baslik = value.Trim();
            }
        }

        public int YayinYili
        {
            get => _yayinYili;
            set
            {
                if (value <= 0)
                {
                    throw new GecersizIslemException("Yayın yılı pozitif bir değer olmalıdır.");
                }

                if (value > DateTime.Now.Year)
                {
                    throw new GecersizIslemException($"Yayın yılı gelecekte olamaz (en fazla {DateTime.Now.Year}).");
                }

                _yayinYili = value;
            }
        }

        public MateryalDurumu Durum => _durum;
        public Uye? OduncAlan => _oduncAlan;
        public DateTime? OduncTarihi => _oduncTarihi;

        public DateTime? IadeTarihi => _oduncTarihi.HasValue
            ? _oduncTarihi.Value.AddDays(OduncSuresiGun())
            : null;

        protected Materyal(string baslik, int yayinYili)
        {
            Baslik = baslik;
            YayinYili = yayinYili;
            _durum = MateryalDurumu.Rafta;
            _oduncAlan = null;
            _oduncTarihi = null;
            _id = ++_sonId;
        }

        public abstract int OduncSuresiGun();

        public bool GeciktiMi()
        {
            return _durum == MateryalDurumu.OduncVerildi
                && IadeTarihi.HasValue
                && DateTime.Now.Date > IadeTarihi.Value.Date;
        }

        public int GecikenGunSayisi()
        {
            if (!GeciktiMi() || !IadeTarihi.HasValue)
            {
                return 0;
            }

            return (DateTime.Now.Date - IadeTarihi.Value.Date).Days;
        }

        public decimal GecikmeCezasi()
        {
            return GecikenGunSayisi() * GunlukGecikmeCezasi;
        }

        internal void OduncVerildiOlarakIsaretle(Uye uye, DateTime oduncTarihi)
        {
            _durum = MateryalDurumu.OduncVerildi;
            _oduncAlan = uye;
            _oduncTarihi = oduncTarihi;
        }

        internal void RaftaOlarakIsaretle()
        {
            _durum = MateryalDurumu.Rafta;
            _oduncAlan = null;
            _oduncTarihi = null;
        }

        public virtual bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            return _baslik.Contains(metin.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            string durumBilgisi = _durum == MateryalDurumu.Rafta
                ? "Rafta"
                : $"Ödünçte ({_oduncAlan?.AdSoyad}, Son İade: {IadeTarihi:dd.MM.yyyy})";

            return $"[{GetType().Name} #{_id}] {_baslik} ({_yayinYili}) | Durum: {durumBilgisi}";
        }
    }
}
