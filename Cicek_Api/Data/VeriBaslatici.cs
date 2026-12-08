using Cicek_Api.Entities;
using Cicek_Api.Yardimcilar;

namespace Cicek_Api.Data;

public static class VeriBaslatici
{
    public static void Baslat(CicekDbContext db)
    {
        if (!db.Kullanicilar.Any())
        {
            db.Kullanicilar.Add(new Kullanici
            {
                Ad = "Admin",
                Soyad = "Yönetici",
                Email = "admin@cicek.com",
                SifreHash = SifreYardimci.Hashle("Admin123!"),
                Rol = "Admin",
                Telefon = "05000000000"
            });
            db.SaveChanges();
        }

        if (!db.Kategoriler.Any())
        {
            var oda = new Kategori { Ad = "Salon Bitkileri", Aciklama = "Evin içinde yetişen bitkiler" };
            var gul = new Kategori { Ad = "Güller", Aciklama = "Buket ve saksı güller" };
            var sukulent = new Kategori { Ad = "Sukulentler", Aciklama = "Az bakım isteyen bitkiler" };
            db.Kategoriler.AddRange(oda, gul, sukulent);
            db.SaveChanges();

            db.Cicekler.AddRange(
                new Cicek { Ad = "Kırmızı Gül Buketi", Aciklama = "11 adet kırmızı gül", Fiyat = 450, KategoriId = gul.Id, IsikIhtiyaci = "Çok", SulamaSikligi = "Orta", BakimZorlugu = "Orta", Stok = new Stok { Miktar = 25 } },
                new Cicek { Ad = "Pembe Saksı Gülü", Aciklama = "Saksıda pembe gül", Fiyat = 220, KategoriId = gul.Id, IsikIhtiyaci = "Çok", SulamaSikligi = "Orta", BakimZorlugu = "Orta", Stok = new Stok { Miktar = 15 } },
                new Cicek { Ad = "Orkide", Aciklama = "Beyaz phalaenopsis orkide", Fiyat = 520, KategoriId = oda.Id, IsikIhtiyaci = "Orta", SulamaSikligi = "Az", BakimZorlugu = "Zor", Stok = new Stok { Miktar = 10 } },
                new Cicek { Ad = "Paşa Kılıcı", Aciklama = "Dayanıklı salon bitkisi", Fiyat = 300, KategoriId = oda.Id, IsikIhtiyaci = "Az", SulamaSikligi = "Az", BakimZorlugu = "Kolay", Stok = new Stok { Miktar = 30 } },
                new Cicek { Ad = "Aloe Vera", Aciklama = "Şifalı sukulent", Fiyat = 120, KategoriId = sukulent.Id, IsikIhtiyaci = "Çok", SulamaSikligi = "Az", BakimZorlugu = "Kolay", Stok = new Stok { Miktar = 40 } },
                new Cicek { Ad = "Echeveria", Aciklama = "Rozet formlu sukulent", Fiyat = 90, KategoriId = sukulent.Id, IsikIhtiyaci = "Çok", SulamaSikligi = "Az", BakimZorlugu = "Kolay", Stok = new Stok { Miktar = 3 } }
            );
            db.SaveChanges();
        }
    }
}
