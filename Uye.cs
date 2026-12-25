using System;
using System.Collections.Generic;

namespace KutuphaneKatalogu
{
    public class Uye : IAranabilir
    {
        private static int _sonId = 0;

        private readonly int _id;
        private string _adSoyad = string.Empty;
        private string _telefon = string.Empty;
        private readonly List<Materyal> _elindekiMateryaller = new List<Materyal>();

        public int Id => _id;

        public string AdSoyad
        {
            get => _adSoyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Üye adı soyadı boş olamaz.");
                }

                _adSoyad = value.Trim();
            }
        }

        public string Telefon
        {
            get => _telefon;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Telefon numarası boş olamaz.");
                }

                _telefon = value.Trim();
            }
        }

        public IReadOnlyList<Materyal> ElindekiMateryaller => _elindekiMateryaller.AsReadOnly();

        public Uye(string adSoyad, string telefon)
        {
            AdSoyad = adSoyad;
            Telefon = telefon;
            _id = ++_sonId;
        }

        internal void MateryalEkle(Materyal materyal)
        {
            _elindekiMateryaller.Add(materyal);
        }

        internal void MateryalCikar(Materyal materyal)
        {
            _elindekiMateryaller.Remove(materyal);
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            string aranan = metin.Trim();
            return _adSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase)
                || _telefon.Contains(aranan, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"[Üye #{_id}] {_adSoyad} | Tel: {_telefon} | Elindeki Materyal: {_elindekiMateryaller.Count}";
        }
    }
}
