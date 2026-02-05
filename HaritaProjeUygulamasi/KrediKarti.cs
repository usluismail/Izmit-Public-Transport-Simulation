using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class KrediKarti : IOdemeYontemi
    {
        public double OdemeIslemi(double ucret) => ucret * 1.1; // %5 komisyon
    }

}
