using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class UcretHesaplayici
    {
        public static double Hesapla(Yolcu yolcu, IOdemeYontemi odemeYontemi, double normalUcret)
        {
            double indirimli = yolcu.UcretHesapla(normalUcret);
            return odemeYontemi.OdemeIslemi(indirimli);
        }
    }

}
