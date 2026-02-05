using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.Logging;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HaritaProjeUygulamasi
{
    public partial class IzmitYolculukSistemi : Form
    {
        private Sehir sehir;
        private Konum tiklananKonum;
        private Konum kullaniciKonumu;
        private Durak baslangicDurak;
        private Durak hedefDurak;
        private Konum hedefKonum;
        private Graf graf;
        private List<List<Durak>> alternatifYollar = new List<List<Durak>>();
        private Yolcu secilenYolcu;
        private IOdemeYontemi secilenOdemeYontemi;

        public IzmitYolculukSistemi()
        {
            InitializeComponent();
            LoadData();
            InitializeWebView();
            this.Load += new EventHandler(Form2_Load);


        }

        private void LoadData()
        {
            try
            {
                string jsonPath = @"C:\Users\İsmail\Desktop\yazlab projeleri portföy\2.sınıf\2. sinif2.donem1.proje\2. sınıf 2.dönem\veriseti.json"; // JSON dosya yolu
                sehir = DosyaOku.LoadJsonData(jsonPath); // JSON'dan veri oku

                if (sehir == null || sehir.Duraklar.Count == 0)
                {
                    MessageBox.Show("JSON verisi yüklenemedi veya durak bilgisi boş!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("JSON verisi okunurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
      
        private async void InitializeWebView()
        {
            try
            {
                await webView2.EnsureCoreWebView2Async();

                webView2.CoreWebView2InitializationCompleted += (sender, e) =>
                {
                    if (e.IsSuccess)
                    {
                        webView2.CoreWebView2.WebMessageReceived += WebView2_WebMessageReceived;
                        DuraklariHaritayaGonder();
                    }
                    else
                    {
                        MessageBox.Show("WebView2 yüklenirken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                webView2.Source = new Uri("C:\\Users\\İsmail\\Desktop\\yazlab projeleri portföy\\2.sınıf\\2. sinif2.donem1.proje\\leaflet_map_form2.html");
                                           
                await Task.Delay(2000); 

                if (webView2.CoreWebView2 != null)
                {
                    webView2.CoreWebView2.WebMessageReceived += WebView2_WebMessageReceived; 
                    DuraklariHaritayaGonder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("WebView2 başlatılırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }





        private void DuraklariHaritayaGonder()
        {
            if (sehir == null || sehir.Duraklar == null || sehir.Duraklar.Count == 0)
            {
                MessageBox.Show("Durak bilgisi eksik, haritaya gönderilemiyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var durakListesi = new List<object>();

            foreach (var durak in sehir.Duraklar)
            {
                durakListesi.Add(new
                {
                    name = durak.Ad,
                    lat = durak.Konum.Enlem,
                    lon = durak.Konum.Boylam
                });
            }

            string jsonData = JsonConvert.SerializeObject(durakListesi);

            if (webView2.CoreWebView2 != null)
            {
                webView2.CoreWebView2.PostWebMessageAsString(jsonData);
            }
            else
            {
                MessageBox.Show("WebView2 başlatılmadı, duraklar haritaya gönderilemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void menuBaslangicSec_Click(object sender, EventArgs e)
        {
            kullaniciKonumu = tiklananKonum;
            baslangicDurak = EnYakinDuragiBul(kullaniciKonumu, sehir.Duraklar);
            txtKonum.Text = $"📌 Konum: ({tiklananKonum.Enlem:F5}, {tiklananKonum.Boylam:F5})";
            txtEnYakinDurak.Text = $"📍 {baslangicDurak.Ad} ({kullaniciKonumu.Enlem:F5}, {kullaniciKonumu.Boylam:F5})";
            MessageBox.Show("Başlangıç konumu seçildi.");
        }

        private void menuHedefSec_Click(object sender, EventArgs e)
        {
            hedefKonum = tiklananKonum;
            hedefDurak = EnYakinDuragiBul(hedefKonum, sehir.Duraklar);
            txtHedefKonum.Text = $"🎯{hedefDurak.Ad} ({hedefKonum.Enlem:F5}, {hedefKonum.Boylam:F5})";
            ComboBoxHedefRota.Text = $"🎯 Hedef: ({hedefKonum.Enlem:F5}, {hedefKonum.Boylam:F5})";
            MessageBox.Show("Hedef konumu seçildi.");
        }

        // Kullanıcının tıkladığı konumu al
        private void WebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                string jsonData = e.WebMessageAsJson;

                if (jsonData.StartsWith("\"") && jsonData.EndsWith("\""))
                    jsonData = JsonConvert.DeserializeObject<string>(jsonData);

                var jsonObject = JObject.Parse(jsonData);

                double lat = jsonObject["lat"].ToObject<double>();
                double lng = jsonObject["lng"].ToObject<double>();
                // Noktayı kaydet
                tiklananKonum = new Konum(lat, lng); ;
                ContextMenuStrip1.Show(Cursor.Position);

            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ Hata oluştu: " + ex.Message);
            }
        }


        private Durak EnYakinDuragiBul(Konum kullaniciKonumu, List<Durak> duraklar)
        {
            Durak enYakinDurak = null;
            double minMesafe = double.MaxValue;

            foreach (var durak in duraklar)
            {
                double mesafe = MesafeHesaplayici.HaversineMesafe(kullaniciKonumu.Enlem, kullaniciKonumu.Boylam,
                                                           durak.Konum.Enlem, durak.Konum.Boylam);
                if (mesafe < minMesafe)
                {
                    minMesafe = mesafe;
                    enYakinDurak = durak;
                }
            }

            return 
                enYakinDurak;
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            
            graf = new Graf();
            graf.GrafaVeriEkle(sehir);

            // Hedef durakları yükle (ComboBox için)
            ComboBoxHedefRota.Items.Clear();
            foreach (var durak in sehir.Duraklar)
            {
                ComboBoxHedefRota.Items.Add(durak.Ad);
            }
        }

        private void ComboBoxHedefRota_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            string secilenDurakAdi = ComboBoxHedefRota.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(secilenDurakAdi))
            {
                hedefDurak = sehir.Duraklar.FirstOrDefault(d => d.Ad == secilenDurakAdi);
            }
        }

        private void UygunRotayiBul_Click(object sender, EventArgs e)
        {
            
            if (radioKullaniciOgrenci.Checked)
                secilenYolcu = new Ogrenci();
            else if (radioKullaniciYasli.Checked)
                secilenYolcu = new Yasli();
            else if (radioKullaniciYetiskin.Checked)
                secilenYolcu = new Genel(); 
            else
            {
                MessageBox.Show("Lütfen bir kullanıcı tipi seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (radioOdemeKenkart.Checked)
                secilenOdemeYontemi = new KentKart();
            else if (radioOdemeKredi.Checked)
                secilenOdemeYontemi = new KrediKarti();
            else if (radioOdemeNakit.Checked)
                secilenOdemeYontemi = new Nakit(); 
            else
            {
                MessageBox.Show("Lütfen bir ödeme yöntemi seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            listBoxRotaGoster.Items.Clear();
            listBoxGuzergahlariGoster.Items.Clear();
            alternatifYollar.Clear();

            if (baslangicDurak == null || hedefDurak == null)
            {
                MessageBox.Show("Lütfen başlangıç ve hedef durakları seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double kullaniciHedefMesafe = MesafeHesaplayici.HaversineMesafe(
                kullaniciKonumu.Enlem, kullaniciKonumu.Boylam,
                hedefKonum.Enlem, hedefKonum.Boylam
            );

            // 🛤 En Kısa Rota
            var enKisaYol = graf.EnKisaYoluBul(baslangicDurak.ID, hedefDurak.ID);
            if (enKisaYol.Count > 0)
            {
                listBoxRotaGoster.Items.Add("🛤 En Kısa Rota");
                alternatifYollar.Add(enKisaYol);
                RotaYazdir(enKisaYol, "🛤 En Kısa Rota");
            }

            // 🚖 Sadece Taksi Seçeneği
            if (kullaniciHedefMesafe > 0)
            {
                listBoxRotaGoster.Items.Add("🔹 🚖 Sadece Taksi (Daha hızlı, ancak maliyetli)");
                alternatifYollar.Add(new List<Durak> { null });
            }

            // 🔀 Tüm Yollar
            var tumYollar = graf.TumYollariBul(baslangicDurak.ID, hedefDurak.ID, maxDerinlik: 15, maxYol: 50);

            var alternatifler = tumYollar
                .Where(y => y.Count > 1 && !YolAyniMi(y, enKisaYol))
                .Where(y => !graf.GeriyeDonusVarMi(y)) // Geriye dönüşlü yolları filtrele
                .Select(y => new { Yol = y, Bilgi = graf.YolBilgileriniHesapla(y) })
                .OrderBy(y => y.Bilgi.aktarma) // Önce aktarma sayısına göre sırala
                .ThenBy(y => y.Bilgi.sure) // Sonra süreye göre
                .Take(10) // En fazla 10 alternatif göster
                .ToList();

            foreach (var y in alternatifler)
            {
                var yol = y.Yol;
                var (sure, ucret, mesafe, aktarma) = y.Bilgi;

                bool sadeceOtobus = yol.All(d => d is OtobusDuragi);
                bool sadeceTramvay = yol.All(d => d is TramvayDuragi);
                bool tramvayli = yol.Any(d => d is TramvayDuragi);
                bool otobuslu = yol.Any(d => d is OtobusDuragi);

                string rotaEtiketi;

                if (sadeceOtobus)
                    rotaEtiketi = $"🔹 🚍 Sadece Otobüs ({sure} dk, {ucret:F2} TL)";
                else if (sadeceTramvay)
                    rotaEtiketi = $"🔹 🚋 Sadece Tramvay ({sure} dk, {ucret:F2} TL)";
                else if (tramvayli && otobuslu)
                    rotaEtiketi = $"🔹 🚋➕🚍 Karışık Rota ({sure} dk, {ucret:F2} TL)";
                else
                    rotaEtiketi = $"🔹 🔀 Alternatif Rota ({sure} dk, {ucret:F2} TL)";

                listBoxRotaGoster.Items.Add(rotaEtiketi);
                alternatifYollar.Add(yol);
                RotaYazdir(yol, rotaEtiketi);
            }


        }
        private void RotaYazdir(List<Durak> yol, string rotaAdi)
        {
            // Debug amaçlı rota yazdırma - gerekirse açılabilir
        }

        private bool YolAyniMi(List<Durak> yol1, List<Durak> yol2)
        {
            if (yol1 == null || yol2 == null || yol1.Count != yol2.Count) return false;
            for (int i = 0; i < yol1.Count; i++)
            {
                if (yol1[i].ID != yol2[i].ID) return false;
            }
            return true;
        }


        private void listBoxRotaGoster_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBoxGuzergahlariGoster.Items.Clear();
            int index = listBoxRotaGoster.SelectedIndex;
            if (index < 0 || index >= alternatifYollar.Count) return;

            var secilenYol = alternatifYollar[index];

            if (secilenYol == null || (secilenYol.Count == 1 && secilenYol[0] == null))
            {
                listBoxGuzergahlariGoster.Items.Add("🚖 Sadece Taksi ile Git:");
                double mesafe = MesafeHesaplayici.HaversineMesafe(
                    kullaniciKonumu.Enlem, kullaniciKonumu.Boylam,
                    hedefKonum.Enlem, hedefKonum.Boylam);
                double taksiUcreti = sehir.TaksiBilgisi.UcretHesapla(mesafe);

                listBoxGuzergahlariGoster.Items.Add($"📏 Mesafe: {mesafe:F2} km");
                listBoxGuzergahlariGoster.Items.Add($"💰 Ücret: {taksiUcreti:F2} TL");
                listBoxGuzergahlariGoster.Items.Add($"⏱️ Süre: {(mesafe / 50 * 60):F0} dk");
                // 📌 Taksi çizgisini HTML tarafına gönder
                string script = $"drawRouteLine({kullaniciKonumu.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{kullaniciKonumu.Boylam.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefKonum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefKonum.Boylam.ToString(CultureInfo.InvariantCulture)}, 'taxi')";
                webView2.CoreWebView2.ExecuteScriptAsync("clearAllLines();");
                webView2.CoreWebView2.ExecuteScriptAsync(script);
            }
            else
            {
                GosterGuzergah(secilenYol, secilenYolcu, secilenOdemeYontemi);
            }

        }
        private void GosterGuzergah(List<Durak> guzergah, Yolcu yolcu, IOdemeYontemi odeme)
        {
            listBoxGuzergahlariGoster.Items.Clear();
            listBoxGuzergahlariGoster.Items.Add("🚏 Güzergah Detayları:");
            // Başlangıç için işaretleyici:
            webView2.CoreWebView2.ExecuteScriptAsync($"drawStartMarker({kullaniciKonumu.Enlem.ToString(CultureInfo.InvariantCulture)}, {kullaniciKonumu.Boylam.ToString(CultureInfo.InvariantCulture)});");

            webView2.CoreWebView2.ExecuteScriptAsync($"drawEndMarker({hedefKonum.Enlem.ToString(CultureInfo.InvariantCulture)}, {hedefKonum.Boylam.ToString(CultureInfo.InvariantCulture)});");
            webView2.CoreWebView2.ExecuteScriptAsync("clearAllLines();");


            double mesafe = MesafeHesaplayici.HaversineMesafe(
                kullaniciKonumu.Enlem, kullaniciKonumu.Boylam,
                baslangicDurak.Konum.Enlem, baslangicDurak.Konum.Boylam);

            double taksiUcreti = 0;
            string ilkAdimBilgisi = mesafe <= 3
                ? $"🔹 {baslangicDurak.Ad} ({mesafe * 1000:F0} m) → 🚶 Yürüme = 0 TL"
                : $"🔹 {baslangicDurak.Ad} ({mesafe:F2} km) → 🚖 Taksi = {(taksiUcreti = sehir.TaksiBilgisi.UcretHesapla(mesafe)):F2} TL";

            listBoxGuzergahlariGoster.Items.Add("📍 Kullanıcı Konumuna En Yakın Durak:");
            listBoxGuzergahlariGoster.Items.Add(ilkAdimBilgisi);
            listBoxGuzergahlariGoster.Items.Add("___________________________________________________________________________\n");
            // 🌐 Başlangıç çizgisini çiz
            string turIlkAdim = mesafe <= 3 ? "walk" : "taxi";
            string scriptIlk = $"drawRouteLine({kullaniciKonumu.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                               $"{kullaniciKonumu.Boylam.ToString(CultureInfo.InvariantCulture)}, " +
                               $"{baslangicDurak.Konum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                               $"{baslangicDurak.Konum.Boylam.ToString(CultureInfo.InvariantCulture)}, '{turIlkAdim}')";
            webView2.CoreWebView2.ExecuteScriptAsync(scriptIlk);
            double toplamMesafe = mesafe;
            double toplamUcret = taksiUcreti;
            double toplamSure = 0;

            for (int i = 0; i < guzergah.Count - 1; i++)
            {
                Durak mevcut = guzergah[i];
                Durak sonraki = guzergah[i + 1];

                var baglanti = mevcut.Baglantilar.FirstOrDefault(b => b.DurakID == sonraki.ID);

                if (baglanti != null)
                {
                    toplamMesafe += baglanti.Mesafe;
                    toplamSure += baglanti.Sure;
                    double indirimliUcret = UcretHesaplayici.Hesapla(secilenYolcu, secilenOdemeYontemi, baglanti.Ucret);
                    toplamUcret += indirimliUcret;


                    string satir = $"{i + 1}️⃣ {mevcut.Ad} → {sonraki.Ad} ";
                    string tur = "";
                    if (baglanti.Mesafe == 0)
                    {
                        satir += "(🔄 Transfer)";
                        tur = "transfer";
                    }
                    else if (mevcut is OtobusDuragi)
                    {
                        satir += "(🚌 Otobüs)";
                        tur = "bus";
                    }
                    else if (mevcut is TramvayDuragi)
                    {
                        satir += "(🚋 Tramvay)";
                        tur = "tram";
                    }
                    else
                    {
                        satir += "(🚖 Taksi)";
                        tur = "taxi";
                    }
                    string js = $"drawRouteLine({mevcut.Konum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{mevcut.Konum.Boylam.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{sonraki.Konum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{sonraki.Konum.Boylam.ToString(CultureInfo.InvariantCulture)}, '{tur}')";
                    webView2.CoreWebView2.ExecuteScriptAsync(js);

                    string yolcuTipi = secilenYolcu is Ogrenci ? "Öğrenci %60 İndirim" :
                   secilenYolcu is Yasli ? "Yaşlı %100 İndirim" :
                   "";

                    string odemeTipi = secilenOdemeYontemi is KentKart ? " + Kentkart %30 İndirim" :
                                       secilenOdemeYontemi is KrediKarti ? " + Kredi Kartı %10 Komisyon" :
                                       "";

                    string ucretDetay = $"💰 Ücret: {baglanti.Ucret} TL ({yolcuTipi}{odemeTipi} → {indirimliUcret:F2} TL)";
                    listBoxGuzergahlariGoster.Items.Add(satir);
                    listBoxGuzergahlariGoster.Items.Add($"⏳ Süre: {baglanti.Sure} dk");
                    listBoxGuzergahlariGoster.Items.Add(ucretDetay);
                    listBoxGuzergahlariGoster.Items.Add($"📏 Mesafe: {baglanti.Mesafe} km");
                    string script = $"drawRouteLine({mevcut.Konum.Enlem}, {mevcut.Konum.Boylam}, {sonraki.Konum.Enlem}, {sonraki.Konum.Boylam}, '{tur}')";
                    webView2.CoreWebView2.ExecuteScriptAsync(script);

                }
                else if (mevcut.Aktarma != null && mevcut.Aktarma.TransferDurakID == sonraki.ID)
                {
                    toplamSure += mevcut.Aktarma.TransferSure;
                    double indirimliAktarma = UcretHesaplayici.Hesapla(secilenYolcu, secilenOdemeYontemi, mevcut.Aktarma.TransferUcret);
                    toplamUcret += indirimliAktarma;

                    listBoxGuzergahlariGoster.Items.Add($"{i + 1}️⃣ {mevcut.Ad} → {sonraki.Ad} (🔁 Aktarma)");
                    listBoxGuzergahlariGoster.Items.Add($"⏳ Süre: {mevcut.Aktarma.TransferSure} dk");
                    listBoxGuzergahlariGoster.Items.Add($"💰 Ücret: {mevcut.Aktarma.TransferUcret:F2} TL");
                    listBoxGuzergahlariGoster.Items.Add("📏 Mesafe: 0 km");
                    // Aktarma çizgisi
                    string script = $"drawRouteLine({mevcut.Konum.Enlem}, {mevcut.Konum.Boylam}, {sonraki.Konum.Enlem}, {sonraki.Konum.Boylam}, 'transfer')";
                    webView2.CoreWebView2.ExecuteScriptAsync(script);
                }

            }

            listBoxGuzergahlariGoster.Items.Add("___________________________________________________________________________\n");

            double hedefMesafe = MesafeHesaplayici.HaversineMesafe(
                hedefDurak.Konum.Enlem, hedefDurak.Konum.Boylam,
                hedefKonum.Enlem, hedefKonum.Boylam);

            listBoxGuzergahlariGoster.Items.Add("📍 Hedef Konuma Ulaşım:");
            if (hedefMesafe <= 3)
            {
                listBoxGuzergahlariGoster.Items.Add($"🔹 {hedefDurak.Ad} → 🎯 Hedef Konum ({hedefMesafe * 1000:F0} m) → 🚶 Yürüme = 0 TL");
                toplamMesafe += hedefMesafe;
                // 🌐 Yürüme çizgisi
                string script = $"drawRouteLine({hedefDurak.Konum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefDurak.Konum.Boylam.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefKonum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefKonum.Boylam.ToString(CultureInfo.InvariantCulture)}, 'walk')";
                webView2.CoreWebView2.ExecuteScriptAsync(script);
            }
            else
            {
                double hedefTaksiUcreti = sehir.TaksiBilgisi.UcretHesapla(hedefMesafe);
                toplamUcret += hedefTaksiUcreti;
                listBoxGuzergahlariGoster.Items.Add($"🔹 {hedefDurak.Ad} → 🎯 Hedef Konum ({hedefMesafe:F2} km) → 🚖 Taksi = {hedefTaksiUcreti:F2} TL");
                toplamMesafe += hedefMesafe;
                // 🌐 Taksi çizgisi
                string script = $"drawRouteLine({hedefDurak.Konum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefDurak.Konum.Boylam.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefKonum.Enlem.ToString(CultureInfo.InvariantCulture)}, " +
                                $"{hedefKonum.Boylam.ToString(CultureInfo.InvariantCulture)}, 'taxi')";
                webView2.CoreWebView2.ExecuteScriptAsync(script);
            }

            listBoxGuzergahlariGoster.Items.Add("___________________________________________________________________________");
            listBoxGuzergahlariGoster.Items.Add("📊 Toplam Bilgiler:");
            listBoxGuzergahlariGoster.Items.Add($"● ⏳ Süre: {toplamSure} dk");
            listBoxGuzergahlariGoster.Items.Add($"● 💰 Ücret: {toplamUcret:F2} TL");
            listBoxGuzergahlariGoster.Items.Add($"● 📏 Mesafe: {toplamMesafe:F2} km");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 🔹 ListBox'ları temizle
            listBoxRotaGoster.Items.Clear();
            listBoxGuzergahlariGoster.Items.Clear();

            // 🔹 Seçilen konum ve durakları sıfırla
            kullaniciKonumu = null;
            baslangicDurak = null;
            hedefDurak = null;
            hedefKonum = null;

            // 🔹 RadioButton (kullanıcı ve ödeme tipleri) temizle
            foreach (var control in groupBox3.Controls)
                if (control is RadioButton rb) rb.Checked = false;

            foreach (var control in groupBox4.Controls)
                if (control is RadioButton rb) rb.Checked = false;

            // 🔹 Alternatif yollar listesi temizle
            alternatifYollar.Clear();

            // 🔹 Harita üzerindeki çizgileri ve işaretleri temizle
            if (webView2.CoreWebView2 != null)
            {
                webView2.CoreWebView2.ExecuteScriptAsync("clearAllMap();");
            }

            // 🔹 İstersen TextBox'ları da temizle
            txtKonum.Text = "";
            txtEnYakinDurak.Text = "";
            txtHedefKonum.Text = "";

            MessageBox.Show("Tüm veriler sıfırlandı. Harita ve seçimler temizlendi.", "Temizlendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
       
    }
}






















