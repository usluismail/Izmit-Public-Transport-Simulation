using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public abstract class Yolcu
    {
        public abstract double IndirimOrani { get; }

        public virtual double UcretHesapla(double normalUcret)
        {
            return normalUcret * (1 - IndirimOrani);
        }
    }
}
