using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class Transfer
    {
        public string TransferDurakID { get; set; }
        public int TransferSure { get; set; } // Dakika cinsinden
        public double TransferUcret { get; set; } // Ücret

        public Transfer(string transferDurakID, int transferSure, double transferUcret)
        {
            TransferDurakID = transferDurakID;
            TransferSure = transferSure;
            TransferUcret = transferUcret;
        }
    }

}
