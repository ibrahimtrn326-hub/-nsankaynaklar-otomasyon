using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace İnsankaynaklarıotomasyon.Classes
{
   public interface IPerformansHesaplayici
    {
        decimal BasariOraniHesapla(
            decimal hedefDegeri,
            decimal gerceklesenDeger);
    }
}
