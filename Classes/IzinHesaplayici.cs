using System;

namespace İnsankaynaklarıotomasyon.Classes
{
    public class IzinHesaplayici
    {
        public static int YillikIzinHesapla(DateTime iseGirisTarihi)
        {
            DateTime bugun = DateTime.Today;

            if (iseGirisTarihi > bugun)
                throw new ArgumentException("İşe giriş tarihi gelecekte olamaz.");

            int kidemYili = bugun.Year - iseGirisTarihi.Year;

            if (iseGirisTarihi.AddYears(kidemYili) > bugun)
                kidemYili--;

            if (kidemYili < 1)
                return 0;
            else if (kidemYili <= 5)
                return 14;
            else if (kidemYili < 15)
                return 20;
            else
                return 26;
        }
    }
}