using System;

namespace İnsankaynaklarıotomasyon.Classes
{
    public class PerformansHesaplayici : IPerformansHesaplayici
    {
        public decimal BasariOraniHesapla(
            decimal hedefDegeri,
            decimal gerceklesenDeger)
        {
            if (hedefDegeri <= 0)
                throw new ArgumentException("Hedef değeri sıfırdan büyük olmalıdır.");

            return (gerceklesenDeger / hedefDegeri) * 100;
        }
    }
}