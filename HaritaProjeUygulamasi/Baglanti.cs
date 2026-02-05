using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class Baglanti
    {
        public string DurakID { get; set; }
        public double Mesafe { get; set; } // KM cinsinden
        public int Sure { get; set; } // Dakika cinsinden
        public double Ucret { get; set; } // Ücret

        public Baglanti(string durakID, double mesafe, int sure, double ucret)
        {
            DurakID = durakID;
            Mesafe = mesafe;
            Sure = sure;
            Ucret = ucret;
        }
    }

}
