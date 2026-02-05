using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public class Graf
    {
        private Dictionary<string, Durak> duraklar;

        public Graf()
        {
            duraklar = new Dictionary<string, Durak>();
        }

        public void DurakEkle(Durak durak)
        {
            if (!duraklar.ContainsKey(durak.ID))
            {
                duraklar[durak.ID] = durak;
            }
        }

        public void BaglantiEkle(string baslangicID, string hedefID, double mesafe, int sure, double ucret)
        {
            if (duraklar.ContainsKey(baslangicID) && duraklar.ContainsKey(hedefID))
            {
                var mevcutBaglanti = duraklar[baslangicID].Baglantilar.FirstOrDefault(b => b.DurakID == hedefID);

                if (mevcutBaglanti == null)
                {
                    var baglanti = new Baglanti(hedefID, mesafe, sure, ucret);
                    duraklar[baslangicID].Baglantilar.Add(baglanti);
                }
            }
        }

        public void GrafaVeriEkle(Sehir sehir)
        {
            // Önce tüm durakları ekle
            foreach (var durak in sehir.Duraklar)
            {
                if (!duraklar.ContainsKey(durak.ID))
                {
                    Durak yeniDurak;

                    if (durak is OtobusDuragi)
                        yeniDurak = new OtobusDuragi(durak.ID, durak.Ad, durak.Konum, durak.SonDurak, durak.Aktarma);
                    else
                        yeniDurak = new TramvayDuragi(durak.ID, durak.Ad, durak.Konum, durak.SonDurak, durak.Aktarma);

                    DurakEkle(yeniDurak);
                }
            }

            // Transfer noktalarını ekle
            foreach (var durak in sehir.Duraklar)
            {
                if (durak.Aktarma != null)
                {
                    string transferID = durak.Aktarma.TransferDurakID;

                    if (!sehir.Duraklar.Any(d => d.ID == transferID))
                    {
                        continue;
                    }

                    if (!duraklar.ContainsKey(transferID))
                    {
                        Durak transferDurak = new OtobusDuragi(transferID, transferID, new Konum(durak.Konum.Enlem, durak.Konum.Boylam), false, null);
                        DurakEkle(transferDurak);
                    }

                    bool tersBaglantiVar = sehir.Duraklar.Any(d => d.ID == transferID && d.Aktarma?.TransferDurakID == durak.ID);

                    if (!tersBaglantiVar)
                    {
                        BaglantiEkle(durak.ID, transferID, 0, durak.Aktarma.TransferSure, durak.Aktarma.TransferUcret);
                    }
                    else
                    {
                        BaglantiEkle(durak.ID, transferID, 0, durak.Aktarma.TransferSure, durak.Aktarma.TransferUcret);
                        BaglantiEkle(transferID, durak.ID, 0, durak.Aktarma.TransferSure, durak.Aktarma.TransferUcret);
                    }
                }
            }

            // Durak bağlantılarını ekle
            foreach (var durak in sehir.Duraklar)
            {
                foreach (var baglanti in durak.Baglantilar)
                {
                    BaglantiEkle(durak.ID, baglanti.DurakID, baglanti.Mesafe, baglanti.Sure, baglanti.Ucret);
                }
            }
        }

        public List<Durak> EnKisaYoluBul(string baslangicID, string hedefID)
        {
            var mesafeler = new Dictionary<string, double>();
            var oncekiDuraklar = new Dictionary<string, string>();
            var ziyaretEdilenler = new HashSet<string>();
            var kuyruk = new PriorityQueue<string, double>();

            foreach (var durakID in duraklar.Keys)
            {
                mesafeler[durakID] = double.MaxValue;
                oncekiDuraklar[durakID] = null;
            }

            mesafeler[baslangicID] = 0;
            kuyruk.Enqueue(baslangicID, 0);

            while (kuyruk.Count > 0)
            {
                string mevcut = kuyruk.Dequeue();

                if (ziyaretEdilenler.Contains(mevcut)) continue;
                ziyaretEdilenler.Add(mevcut);

                foreach (var baglanti in duraklar[mevcut].Baglantilar)
                {
                    string komsuID = baglanti.DurakID;
                    double yeniMesafe = mesafeler[mevcut] + baglanti.Sure; // süreye göre kıyaslama

                    if (yeniMesafe < mesafeler[komsuID])
                    {
                        mesafeler[komsuID] = yeniMesafe;
                        oncekiDuraklar[komsuID] = mevcut;
                        kuyruk.Enqueue(komsuID, yeniMesafe);
                    }
                }
            }

            // En kısa yol oluşturuluyor
            var yol = new List<Durak>();
            string aktifID = hedefID;

            while (aktifID != null)
            {
                yol.Insert(0, duraklar[aktifID]);
                aktifID = oncekiDuraklar[aktifID];
            }

            // Eğer ilk eleman başlangıç değilse, yol yok demektir
            if (yol.Count == 0 || yol[0].ID != baslangicID)
            {
                return new List<Durak>(); // rota bulunamadı
            }

            return yol;
        }
        public List<List<Durak>> TumYollariBul(string baslangicID, string hedefID, int maxDerinlik = 15, int maxYol = 100)
        {
            List<List<Durak>> bulunanYollar = new List<List<Durak>>();
            HashSet<string> ziyaretEdilen = new HashSet<string>();

            void DFS(Durak simdiki, List<Durak> yol, int derinlik)
            {
                // Maksimum yol sayısına ulaşıldıysa dur
                if (bulunanYollar.Count >= maxYol)
                    return;

                if (derinlik > maxDerinlik)
                    return;

                // Bu durak zaten yolda varsa döngü oluşur, atla
                if (ziyaretEdilen.Contains(simdiki.ID))
                    return;

                ziyaretEdilen.Add(simdiki.ID);
                yol.Add(simdiki);

                if (simdiki.ID == hedefID)
                {
                    // Geriye dönüş kontrolü - aynı fiziksel durağa birden fazla uğranmış mı?
                    if (!GeriyeDonusVarMi(yol))
                    {
                        bulunanYollar.Add(new List<Durak>(yol));
                    }
                }
                else
                {
                    foreach (var baglanti in simdiki.Baglantilar)
                    {
                        if (!duraklar.ContainsKey(baglanti.DurakID))
                            continue;

                        Durak hedefDurak = duraklar[baglanti.DurakID];

                        // Aynı fiziksel durağa (farklı tipte olsa bile) tekrar gitmeyi engelle
                        bool ayniKonumaGidildiMi = yol.Any(d =>
                            NormalizeDurakAdi(d.Ad) == NormalizeDurakAdi(hedefDurak.Ad));

                        // Transfer durumunda aynı isimli farklı tipteki durağa geçişe izin ver
                        bool transferGecisi = baglanti.Mesafe == 0 && 
                            yol.Last().GetType() != hedefDurak.GetType();

                        if (ayniKonumaGidildiMi && !transferGecisi)
                            continue;

                        DFS(hedefDurak, yol, derinlik + 1);
                    }
                }

                yol.RemoveAt(yol.Count - 1);
                ziyaretEdilen.Remove(simdiki.ID);
            }

            if (duraklar.TryGetValue(baslangicID, out var baslangicDurak))
            {
                DFS(baslangicDurak, new List<Durak>(), 0);
            }

            return bulunanYollar;
        }

        // Yolda geriye dönüş olup olmadığını kontrol et
        public bool GeriyeDonusVarMi(List<Durak> yol)
        {
            HashSet<string> normalizeEdilmisAdlar = new HashSet<string>();

            foreach (var durak in yol)
            {
                string normalAd = NormalizeDurakAdi(durak.Ad);
                
                // Transfer noktalarını sayma (aynı fiziksel konum, farklı araç tipi)
                // Ardışık iki durak transfer ise bu normal
                if (!normalizeEdilmisAdlar.Add(normalAd))
                {
                    // Aynı normalize isim daha önce eklenmişse, bu bir transfer mi kontrol et
                    int index = yol.FindIndex(d => NormalizeDurakAdi(d.Ad) == normalAd);
                    int currentIndex = yol.IndexOf(durak);
                    
                    // Ardışık değilse geriye dönüş var
                    if (Math.Abs(currentIndex - index) > 1)
                    {
                        return true;
                    }
                }
            }

            return false;
        }



        private string NormalizeDurakAdi(string ad)
        {
            return ad.ToLower()
                     .Replace("(tram)", "")
                     .Replace("(bus)", "")
                     .Replace("tram", "")
                     .Replace("bus", "")
                     .Replace("(", "")
                     .Replace(")", "")
                     .Trim();
        }
        public (double sure, double ucret, double mesafe, int aktarma) YolBilgileriniHesapla(List<Durak> yol)
        {
            double toplamSure = 0;
            double toplamUcret = 0;
            double toplamMesafe = 0;
            int aktarmaSayisi = 0;

            for (int i = 0; i < yol.Count - 1; i++)
            {
                Durak mevcut = yol[i];
                Durak sonraki = yol[i + 1];

                var baglanti = mevcut.Baglantilar.FirstOrDefault(b => b.DurakID == sonraki.ID);
                if (baglanti != null)
                {
                    toplamSure += baglanti.Sure;
                    toplamUcret += baglanti.Ucret;
                    toplamMesafe += baglanti.Mesafe;

                    if (baglanti.Mesafe == 0)
                        aktarmaSayisi++;
                }
            }

            return (toplamSure, toplamUcret, toplamMesafe, aktarmaSayisi);
        }


    }
}
