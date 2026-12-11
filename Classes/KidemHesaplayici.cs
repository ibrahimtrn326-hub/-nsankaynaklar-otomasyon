
using System;

namespace İnsankaynaklarıotomasyon.Classes
{
    public class KidemHesaplayici
    {
        public static string KidemHesapla(
            DateTime iseGirisTarihi,
            DateTime bordroTarihi)
        {
            if (iseGirisTarihi > bordroTarihi)
                return "Geçersiz tarih";

            int yil = bordroTarihi.Year - iseGirisTarihi.Year;
            int ay = bordroTarihi.Month - iseGirisTarihi.Month;

            if (bordroTarihi.Day < iseGirisTarihi.Day)
                ay--;

            if (ay < 0)
            {
                yil--;
                ay += 12;
            }

            return yil + " yıl " + ay + " ay";
        }
    }
}
