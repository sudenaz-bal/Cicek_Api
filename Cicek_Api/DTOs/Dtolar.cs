namespace Cicek_Api.DTOs;

// Auth
public record KayitDto(string Ad, string Soyad, string Email, string Sifre, string? Telefon);
public record GirisDto(string Email, string Sifre);
public record TokenDto(string Token, string Ad, string Email, string Rol);

// Kullanici
public record KullaniciDto(int Id, string Ad, string Soyad, string Email, string? Telefon, string Rol, DateTime KayitTarihi);
public record ProfilGuncelleDto(string Ad, string Soyad, string? Telefon);
public record RolDegistirDto(string Rol);

// Kategori
public record KategoriDto(int Id, string Ad, string? Aciklama, int CicekSayisi);
public record KategoriKaydetDto(string Ad, string? Aciklama);

// Cicek
public record CicekDto(int Id, string Ad, string? Aciklama, decimal Fiyat, string? ResimUrl, int KategoriId, string KategoriAdi,
    string IsikIhtiyaci, string SulamaSikligi, string BakimZorlugu, bool Aktif, int StokMiktari);

public class CicekKaydetDto
{
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public decimal Fiyat { get; set; }
    public string? ResimUrl { get; set; }
    public int KategoriId { get; set; }
    public string IsikIhtiyaci { get; set; } = "Orta";   // Az, Orta, Çok
    public string SulamaSikligi { get; set; } = "Orta";  // Az, Orta, Çok
    public string BakimZorlugu { get; set; } = "Orta";   // Kolay, Orta, Zor
    public bool Aktif { get; set; } = true;
    public int BaslangicStok { get; set; }               // sadece eklerken kullanılır
}

public class CicekFiltreDto
{
    public string? Arama { get; set; }
    public int? KategoriId { get; set; }
    public string? IsikIhtiyaci { get; set; }
    public string? SulamaSikligi { get; set; }
    public string? BakimZorlugu { get; set; }
    public decimal? MinFiyat { get; set; }
    public decimal? MaxFiyat { get; set; }
}

// Stok
public record StokDto(int Id, int CicekId, string CicekAdi, int Miktar, DateTime SonGuncelleme);
public record StokGuncelleDto(int Miktar);

// Sepet
public record SepetUrunDto(int Id, int CicekId, string CicekAdi, decimal BirimFiyat, int Adet, decimal AraToplam);
public record SepetDto(int Id, List<SepetUrunDto> Urunler, decimal ToplamTutar);
public record SepeteEkleDto(int CicekId, int Adet);
public record AdetGuncelleDto(int Adet);

// Siparis
public record SiparisOlusturDto(string TeslimatAdresi);
public record SiparisDetayDto(int Id, int SiparisId, int CicekId, string CicekAdi, int Adet, decimal BirimFiyat, decimal AraToplam);
public record SiparisDto(int Id, int KullaniciId, DateTime SiparisTarihi, decimal ToplamTutar, string Durum, string TeslimatAdresi, List<SiparisDetayDto> Detaylar);
public record DurumGuncelleDto(string Durum);

// Yorum
public record YorumDto(int Id, int KullaniciId, string KullaniciAdi, int CicekId, int Puan, string? Metin, DateTime Tarih);
public record YorumKaydetDto(int CicekId, int Puan, string? Metin);
public record YorumGuncelleDto(int Puan, string? Metin);

// Favori
public record FavoriDto(int Id, int CicekId, string CicekAdi, decimal Fiyat);
