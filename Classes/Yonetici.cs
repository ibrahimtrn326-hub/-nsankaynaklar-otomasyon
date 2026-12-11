using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İnsankaynaklarıotomasyon.Classes
{
    public class Yonetici : Personel
    {
        public decimal Prim { get; set; }

        public override decimal ToplamMaasHesapla()
        {
            return Maas + Prim;
        }
    }
}
