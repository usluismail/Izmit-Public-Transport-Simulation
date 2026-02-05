using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class KentKart : IOdemeYontemi
    {
        public double OdemeIslemi(double ucret) => ucret * 0.70; // %30 indirim
    }

}
