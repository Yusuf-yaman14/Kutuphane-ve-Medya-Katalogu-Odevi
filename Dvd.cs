namespace KutuphaneKatalogu
{
    public class Dvd : Materyal
    {
        private int _sureDakika;

        public int SureDakika
        {
            get => _sureDakika;
            set
            {
                if (value <= 0)
                {
                    throw new GecersizIslemException("DVD süresi sıfırdan büyük olmalıdır.");
                }

                _sureDakika = value;
            }
        }

        public Dvd(string baslik, int yayinYili, int sureDakika)
            : base(baslik, yayinYili)
        {
            SureDakika = sureDakika;
        }

        public override int OduncSuresiGun()
        {
            return 3;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Süre: {_sureDakika} dk | Ödünç: {OduncSuresiGun()} gün";
        }
    }
}
