using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class OtobusDuragi : Durak
    {
        public OtobusDuragi(string id, string ad, Konum konum, bool sonDurak, Transfer? aktarma)
            : base(id, ad, konum, sonDurak, aktarma) { }
    }

}
