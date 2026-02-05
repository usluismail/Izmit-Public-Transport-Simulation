using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class Taksi
    {
        public double AcilisUcreti { get; set; }  // Güncellendi
        public double KmBasiUcret { get; set; }    // Güncellendi
        public Taksi(double acilisUcreti, double kmBasiUcret)
        {
            AcilisUcreti = acilisUcreti;
            KmBasiUcret = kmBasiUcret;
        }
        public double UcretHesapla(double mesafe)
        {
            return AcilisUcreti + (KmBasiUcret * mesafe);
        }
    }

}
