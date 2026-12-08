using System.ComponentModel.DataAnnotations;

namespace Cicek_Api.Entities;

public class Kullanici
{
    public int Id { get; set; }
    [MaxLength(50)] public string Ad { get; set; } = string.Empty;
    [MaxLength(50)] public string Soyad { get; set; } = string.Empty;
    [MaxLength(150)] public string Email { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    [MaxLength(20)] public string? Telefon { get; set; }
    [MaxLength(20)] public string Rol { get; set; } = "Musteri";
    public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;

    public List<Sepet> Sepetler { get; set; } = new();
    public List<Siparis> Siparisler { get; set; } = new();
    public List<Yorum> Yorumlar { get; set; } = new();
    public List<Favori> Favoriler { get; set; } = new();
}

public class Kategori
{
    public int Id { get; set; }
    [MaxLength(100)] public string Ad { get; set; } = string.Empty;
    [MaxLength(300)] public string? Aciklama { get; set; }

    public List<Cicek> Cicekler { get; set; } = new();
}

public class Cicek
{
    public int Id { get; set; }
    [MaxLength(100)] public string Ad { get; set; } = string.Empty;
    [MaxLength(500)] public string? Aciklama { get; set; }
    public decimal Fiyat { get; set; }
    [MaxLength(300)] public string? ResimUrl { get; set; }
    [MaxLength(20)] public string IsikIhtiyaci { get; set; } = "Orta";
    [MaxLength(20)] public string SulamaSikligi { get; set; } = "Orta";
    [MaxLength(20)] public string BakimZorlugu { get; set; } = "Orta";
    public bool Aktif { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public int KategoriId { get; set; }
    public Kategori Kategori { get; set; } = null!;
    public Stok? Stok { get; set; }
}

public class Stok
{
    public int Id { get; set; }
    public int CicekId { get; set; }
    public Cicek Cicek { get; set; } = null!;
    public int Miktar { get; set; }
    public DateTime SonGuncelleme { get; set; } = DateTime.UtcNow;
}

public class Sepet
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public bool Aktif { get; set; } = true;
    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

    public List<SepetUrunu> Urunler { get; set; } = new();
}

public class SepetUrunu
{
    public int Id { get; set; }
    public int SepetId { get; set; }
    public Sepet Sepet { get; set; } = null!;
    public int CicekId { get; set; }
    public Cicek Cicek { get; set; } = null!;
    public int Adet { get; set; }
}

public class Siparis
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public DateTime SiparisTarihi { get; set; } = DateTime.UtcNow;
    public decimal ToplamTutar { get; set; }
    [MaxLength(30)] public string Durum { get; set; } = "Hazırlanıyor";
    [MaxLength(500)] public string TeslimatAdresi { get; set; } = string.Empty;

    public List<SiparisDetay> Detaylar { get; set; } = new();
}

public class SiparisDetay
{
    public int Id { get; set; }
    public int SiparisId { get; set; }
    public Siparis Siparis { get; set; } = null!;
    public int CicekId { get; set; }
    public Cicek Cicek { get; set; } = null!;
    public int Adet { get; set; }
    public decimal BirimFiyat { get; set; }
}

public class Yorum
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public int CicekId { get; set; }
    public Cicek Cicek { get; set; } = null!;
    public int Puan { get; set; }
    [MaxLength(1000)] public string? Metin { get; set; }
    public DateTime Tarih { get; set; } = DateTime.UtcNow;
}

public class Favori
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public Kullanici Kullanici { get; set; } = null!;
    public int CicekId { get; set; }
    public Cicek Cicek { get; set; } = null!;
}
