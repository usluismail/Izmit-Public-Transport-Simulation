using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaritaProjeUygulamasi
{
    public static class MesafeHesaplayici
    {
        private const double DünyaYaricapı = 6371; // Dünya'nın yarıçapı (km)

        // 📌 Haversine formülü ile iki nokta arasındaki mesafeyi hesapla
        public static double HaversineMesafe(double lat1, double lon1, double lat2, double lon2)
        {
            double dLat = DereceyiRadyanaCevir(lat2 - lat1);
            double dLon = DereceyiRadyanaCevir(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(DereceyiRadyanaCevir(lat1)) * Math.Cos(DereceyiRadyanaCevir(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return DünyaYaricapı * c; // Mesafeyi km olarak döndür
        }

        // 📌 Dereceyi radyana çeviren yardımcı fonksiyon
        private static double DereceyiRadyanaCevir(double derece)
        {
            return derece * Math.PI / 180.0;
        }
    }
}
