using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public abstract class Durak
    {
        public string ID { get; set; }
        public string Ad { get; set; }
        public Konum Konum { get; set; }
        public bool SonDurak { get; set; }
        public List<Baglanti> Baglantilar { get; set; } = new List<Baglanti>();
        public Transfer? Aktarma { get; set; } = null;

        protected Durak(string id, string ad, Konum konum, bool sonDurak, Transfer? aktarma)
        {
            ID = id;
            Ad = ad;
            Konum = konum;
            SonDurak = sonDurak;
            Aktarma = aktarma;
        }

        public void BaglantiEkle(Baglanti baglanti)
        {
            Baglantilar ??= new List<Baglanti>(); // Eğer liste null ise başlat
            Baglantilar.Add(baglanti);
        }
        public Baglanti? BaglantiBul(string hedefID)
        {
            return Baglantilar.FirstOrDefault(b => b.DurakID == hedefID);
        }
    }
}