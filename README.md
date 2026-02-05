# İzmit Akıllı Ulaşım Sistemi

Bu proje, Kocaeli Üniversitesi Yazılım Laboratuvarı dersi kapsamında geliştirdiğim bir şehir içi toplu taşıma rota planlama uygulamasıdır. İzmit ilçesindeki otobüs ve tramvay duraklarını kullanarak kullanıcının belirlediği iki nokta arasında en uygun güzergahı hesaplıyor.

## Ne Yapıyor?

Uygulama temel olarak şunları yapıyor:
- Harita üzerinde başlangıç ve hedef noktası seçebiliyorsunuz
- Seçtiğiniz noktalara en yakın durakları otomatik buluyor
- Dijkstra algoritmasıyla en kısa rotayı hesaplıyor
- Alternatif güzergahları da listeliyor (sadece otobüs, sadece tramvay, karışık vs.)
- Yolcu tipine göre indirim uyguluyor (öğrenci %60, yaşlı %100)
- Ödeme yöntemine göre fiyat ayarlıyor (kentkart %30 indirim, kredi kartı %10 komisyon)
- Taksi seçeneğini de gösteriyor

## Kullanılan Teknolojiler

- **C# / .NET 8** - Windows Forms uygulaması
- **WebView2** - Harita görüntüleme için
- **Leaflet.js** - Açık kaynak harita kütüphanesi
- **Newtonsoft.Json** - JSON dosyasından veri okuma

## Proje Yapısı

Projeyi tasarlarken nesne yönelimli programlama prensiplerini uygulamaya çalıştım:

```
├── Graf.cs           → Graf yapısı, Dijkstra ve DFS algoritmaları
├── Durak.cs          → Abstract sınıf, tüm durakların temeli
├── OtobusDuragi.cs   → Otobüs durağı sınıfı
├── TramvayDuragi.cs  → Tramvay durağı sınıfı
├── Yolcu.cs          → Abstract yolcu sınıfı
├── Ogrenci.cs        → Öğrenci yolcu tipi (%60 indirim)
├── Yasli.cs          → Yaşlı yolcu tipi (%100 indirim)
├── Genel.cs          → Genel yolcu tipi
├── IOdemeYontemi.cs  → Ödeme interface'i
├── KentKart.cs       → Kentkart ödeme (%30 indirim)
├── KrediKarti.cs     → Kredi kartı (%10 komisyon)
├── Nakit.cs          → Nakit ödeme
├── UcretHesaplayici.cs → Ücret hesaplama
├── MesafeHesaplayici.cs → Haversine formülü ile mesafe
├── Taksi.cs          → Taksi ücret hesaplama
└── Form2.cs          → Ana uygulama formu
```

## Algoritma

### En Kısa Yol (Dijkstra)
Rota bulmak için Dijkstra algoritmasını kullandım. Graf yapısında her durak bir düğüm, duraklar arası bağlantılar ise kenar olarak tanımlandı. Kenar ağırlığı olarak süreyi baz aldım çünkü kullanıcılar genelde en hızlı rotayı tercih ediyor.

### Alternatif Rotalar (DFS)
Alternatif rotalar için DFS (Derinlik Öncelikli Arama) kullandım. Bu sayede:
- Tüm olası yolları bulabiliyorum
- Geriye dönüşlü (anlamsız) rotaları filtreliyorum
- Transfer noktalarını doğru şekilde ayırt ediyorum
- Maksimum 10 alternatif rota gösteriyorum

### Transfer Mantığı
JSON'daki yapıya sadık kalarak tek yönlü bağlantıları korudum. Transfer noktalarında otobüs-tramvay geçişi yapılabiliyor ve bu geçişler ayrı ücret/süre olarak hesaplanıyor.

## Nasıl Çalıştırılır?

1. Visual Studio 2022'de projeyi açın
2. NuGet paketlerinin yüklü olduğundan emin olun (Newtonsoft.Json, WebView2)
3. `veriseti.json` dosyasının doğru konumda olduğunu kontrol edin
4. Projeyi derleyip çalıştırın

## Kullanım

1. Uygulama açıldığında İzmit haritası görünüyor
2. Haritada sağ tıklayarak başlangıç noktası seçin
3. Yine sağ tıklayarak hedef noktası seçin
4. Kullanıcı tipini seçin (Öğrenci/Yaşlı/Yetişkin)
5. Ödeme yöntemini seçin (Kentkart/Kredi Kartı/Nakit)
6. "Uygun Rotayı Bul" butonuna tıklayın
7. Sol tarafta alternatif rotalar listelenir
8. Bir rotaya tıklayınca detayları ve haritada çizimi görürsünüz

## Bilinen Sınırlamalar

- Şu an sadece İzmit ilçesi için çalışıyor
- Gerçek zamanlı trafik bilgisi yok
- Durak verileri statik JSON dosyasından okunuyor

## Geliştirici Notları

Bu projeyi yaparken graf veri yapılarını ve en kısa yol algoritmalarını pratikte nasıl kullanacağımı öğrendim. Özellikle DFS ile alternatif rota bulma ve gereksiz yolları filtreleme kısmı biraz uğraştırdı. Harita entegrasyonu da ilginçti, WebView2 sayesinde Leaflet.js'i Windows Forms içinde kullanabilmek işimi kolaylaştırdı.

---

*2. Sınıf Bahar Dönemi - Yazılım Laboratuvarı Projesi*
