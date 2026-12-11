using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İnsankaynaklarıotomasyon.Classes
{
    public class Personel
    {
        public int PersonelId { get; set; }
         public string Ad { get; set; }
         public string Soyad { get; set; }
          public string Departman { get; set; }
          public string Pozisyon { get; set; }
         public DateTime IseGirisTarihi { get; set; }
        private decimal maas;
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string PersonelTuru { get; set; }

        public decimal Maas
        {
            get
            {
                return maas;
            }
            set
            {
                if (value >= 0)
                {
                    maas = value;
                }
            }
        }
        public virtual decimal ToplamMaasHesapla()
        {
            return Maas;
        }
        public decimal ToplamMaas
        {
            get { return ToplamMaasHesapla(); }
        }

    }
}
