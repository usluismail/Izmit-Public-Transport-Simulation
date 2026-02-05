using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class Konum
    {
        public double Enlem { get; set; }
        public double Boylam { get; set; }

        public Konum(double enlem, double boylam)
        {
            Enlem = enlem;
            Boylam = boylam;
        }
    }

}
