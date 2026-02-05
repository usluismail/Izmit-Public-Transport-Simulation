using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace HaritaProjeUygulamasi
{
    public static class DosyaOku
    {
        public static Sehir LoadJsonData(string filePath)
        {
            try
            {
                string jsonText = File.ReadAllText(filePath);
                dynamic jsonData = JsonConvert.DeserializeObject(jsonText);

                Taksi taksiBilgisi = new Taksi((double)jsonData["taxi"]["openingFee"], (double)jsonData["taxi"]["costPerKm"]);
                Sehir sehir = new Sehir((string)jsonData["city"], taksiBilgisi);

                foreach (var durak in jsonData["duraklar"])
                {
                    Konum konum = new Konum((double)durak["lat"], (double)durak["lon"]);
                    Transfer? aktarma = durak["transfer"] != null
                        ? new Transfer((string)durak["transfer"]["transferStopId"], (int)durak["transfer"]["transferSure"], (double)durak["transfer"]["transferUcret"])
                        : null;

                    Durak yeniDurak = (string)durak["type"] == "bus"
                        ? new OtobusDuragi((string)durak["id"], (string)durak["name"], konum, (bool)durak["sonDurak"], aktarma)
                        : new TramvayDuragi((string)durak["id"], (string)durak["name"], konum, (bool)durak["sonDurak"], aktarma);

                    foreach (var baglanti in durak["nextStops"])
                    {
                        yeniDurak.BaglantiEkle(new Baglanti((string)baglanti["stopId"], (double)baglanti["mesafe"], (int)baglanti["sure"], (double)baglanti["ucret"]));
                    }

                    sehir.DurakEkle(yeniDurak);
                }

                return sehir;
            }
            catch (Exception ex)
            {
                throw new Exception("JSON verisi okunurken hata oluştu: " + ex.Message);
            }
        }
    }

}


