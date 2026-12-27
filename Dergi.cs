namespace KutuphaneKatalogu
{
    public class Dergi : Materyal
    {
        private int _sayiNo;

        public int SayiNo
        {
            get => _sayiNo;
            set
            {
                if (value <= 0)
                {
                    throw new GecersizIslemException("Dergi sayı numarası sıfırdan büyük olmalıdır.");
                }

                _sayiNo = value;
            }
        }

        public Dergi(string baslik, int yayinYili, int sayiNo)
            : base(baslik, yayinYili)
        {
            SayiNo = sayiNo;
        }

        public override int OduncSuresiGun()
        {
            return 7;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Sayı No: {_sayiNo} | Süre: {OduncSuresiGun()} gün";
        }
    }
}
