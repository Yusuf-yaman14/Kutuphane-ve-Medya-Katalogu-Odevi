using System;

namespace KutuphaneKatalogu
{
    public class GecersizIslemException : Exception
    {
        public GecersizIslemException(string mesaj) : base(mesaj)
        {
        }
    }
}
