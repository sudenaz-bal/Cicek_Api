using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface ISiparisService
{
    Task<SiparisDto> OlusturAsync(int kullaniciId, SiparisOlusturDto dto);
    Task<List<SiparisDto>> BenimSiparislerimAsync(int kullaniciId);
    Task<List<SiparisDto>> TumSiparislerAsync();
    Task<SiparisDto> GetirAsync(int id, int kullaniciId, bool admin);
    Task<SiparisDto> DurumGuncelleAsync(int id, string durum);
    Task<List<SiparisDetayDto>> DetaylariGetirAsync(int siparisId, int kullaniciId, bool admin);
    Task<SiparisDetayDto> DetayGetirAsync(int detayId, int kullaniciId, bool admin);
}

public class SiparisService(IRepository<Siparis> siparisRepo, IRepository<Sepet> sepetRepo) : ISiparisService
{
    private static readonly string[] Durumlar = { "Hazırlanıyor", "Yolda", "Teslim Edildi", "İptal" };

    private IQueryable<Siparis> SorguDetayli() =>
        siparisRepo.Sorgu().Include(s => s.Detaylar).ThenInclude(d => d.Cicek).ThenInclude(c => c.Stok);

    private static SiparisDto Esle(Siparis s) => new(
        s.Id, s.KullaniciId, s.SiparisTarihi, s.ToplamTutar, s.Durum, s.TeslimatAdresi,
        s.Detaylar.Select(d => new SiparisDetayDto(d.Id, d.SiparisId, d.CicekId, d.Cicek.Ad, d.Adet, d.BirimFiyat, d.BirimFiyat * d.Adet)).ToList());

    private static void YetkiKontrol(Siparis s, int kullaniciId, bool admin)
    {
        if (!admin && s.KullaniciId != kullaniciId) throw new BulunamadiHatasi("Sipariş bulunamadı.");
    }

    public async Task<SiparisDto> OlusturAsync(int kullaniciId, SiparisOlusturDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TeslimatAdresi)) throw new IsHatasi("Teslimat adresi zorunludur.");

        var sepet = await sepetRepo.Sorgu()
            .Include(s => s.Urunler).ThenInclude(u => u.Cicek).ThenInclude(c => c.Stok)
            .FirstOrDefaultAsync(s => s.KullaniciId == kullaniciId && s.Aktif);

        if (sepet == null || sepet.Urunler.Count == 0) throw new IsHatasi("Sepetiniz boş.");

        foreach (var u in sepet.Urunler)
        {
            if (!u.Cicek.Aktif) throw new IsHatasi($"'{u.Cicek.Ad}' artık satışta değil.");
            if ((u.Cicek.Stok?.Miktar ?? 0) < u.Adet) throw new IsHatasi($"'{u.Cicek.Ad}' için yeterli stok yok.");
        }

        var siparis = new Siparis { KullaniciId = kullaniciId, TeslimatAdresi = dto.TeslimatAdresi.Trim() };
        foreach (var u in sepet.Urunler)
        {
            u.Cicek.Stok!.Miktar -= u.Adet;
            u.Cicek.Stok.SonGuncelleme = DateTime.UtcNow;
            siparis.Detaylar.Add(new SiparisDetay { CicekId = u.CicekId, Adet = u.Adet, BirimFiyat = u.Cicek.Fiyat });
        }
        siparis.ToplamTutar = siparis.Detaylar.Sum(d => d.BirimFiyat * d.Adet);
        sepet.Aktif = false;

        await siparisRepo.EkleAsync(siparis);
        await siparisRepo.KaydetAsync();
        return await GetirAsync(siparis.Id, kullaniciId, false);
    }

    public async Task<List<SiparisDto>> BenimSiparislerimAsync(int kullaniciId)
    {
        var liste = await SorguDetayli().Where(s => s.KullaniciId == kullaniciId)
            .OrderByDescending(s => s.SiparisTarihi).ToListAsync();
        return liste.Select(Esle).ToList();
    }

    public async Task<List<SiparisDto>> TumSiparislerAsync()
    {
        var liste = await SorguDetayli().OrderByDescending(s => s.SiparisTarihi).ToListAsync();
        return liste.Select(Esle).ToList();
    }

    public async Task<SiparisDto> GetirAsync(int id, int kullaniciId, bool admin)
    {
        var s = await SorguDetayli().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new BulunamadiHatasi("Sipariş bulunamadı.");
        YetkiKontrol(s, kullaniciId, admin);
        return Esle(s);
    }

    public async Task<SiparisDto> DurumGuncelleAsync(int id, string durum)
    {
        if (!Durumlar.Contains(durum))
            throw new IsHatasi("Durum şunlardan biri olmalıdır: Hazırlanıyor, Yolda, Teslim Edildi, İptal");

        var s = await SorguDetayli().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new BulunamadiHatasi("Sipariş bulunamadı.");
        if (s.Durum == "İptal") throw new IsHatasi("İptal edilmiş siparişin durumu değiştirilemez.");

        if (durum == "İptal")
        {
            foreach (var d in s.Detaylar)
            {
                if (d.Cicek.Stok != null)
                {
                    d.Cicek.Stok.Miktar += d.Adet;
                    d.Cicek.Stok.SonGuncelleme = DateTime.UtcNow;
                }
            }
        }
        s.Durum = durum;
        await siparisRepo.KaydetAsync();
        return Esle(s);
    }

    public async Task<List<SiparisDetayDto>> DetaylariGetirAsync(int siparisId, int kullaniciId, bool admin) =>
        (await GetirAsync(siparisId, kullaniciId, admin)).Detaylar;

    public async Task<SiparisDetayDto> DetayGetirAsync(int detayId, int kullaniciId, bool admin)
    {
        var s = await SorguDetayli().FirstOrDefaultAsync(x => x.Detaylar.Any(d => d.Id == detayId))
                ?? throw new BulunamadiHatasi("Sipariş detayı bulunamadı.");
        YetkiKontrol(s, kullaniciId, admin);
        return Esle(s).Detaylar.First(d => d.Id == detayId);
    }
}
