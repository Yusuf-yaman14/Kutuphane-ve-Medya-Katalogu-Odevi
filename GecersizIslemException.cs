using System;

namespace KutuphaneKatalogu.Hatalar
{
    public class GecersizIslemException : Exception
    {
        public GecersizIslemException(string mesaj) : base(mesaj)
        {
        }
    }
}
