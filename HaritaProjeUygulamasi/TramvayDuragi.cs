using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class TramvayDuragi : Durak
    {
        public TramvayDuragi(string id, string ad, Konum konum, bool sonDurak, Transfer? aktarma)
            : base(id, ad, konum, sonDurak, aktarma) { }
    }

}
