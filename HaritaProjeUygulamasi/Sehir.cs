using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class Sehir
    {
        public string Ad { get; set; }
        public List<Durak> Duraklar { get; set; }
        public Taksi TaksiBilgisi { get; set; }

        public Sehir(string ad,Taksi taksiBilgisi)
        {
            Ad = ad;
            Duraklar = new List<Durak>();
            TaksiBilgisi = taksiBilgisi; 
        }

        public void DurakEkle(Durak durak)
        {
            Duraklar.Add(durak);
        }
    }

}
