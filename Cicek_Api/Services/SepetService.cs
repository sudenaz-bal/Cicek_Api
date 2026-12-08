using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface ISepetService
{
    Task<SepetDto> GetirAsync(int kullaniciId);
    Task<List<SepetUrunDto>> UrunleriListeleAsync(int kullaniciId);
    Task<SepetDto> UrunEkleAsync(int kullaniciId, SepeteEkleDto dto);
    Task<SepetDto> AdetGuncelleAsync(int kullaniciId, int sepetUrunId, int adet);
    Task<SepetDto> UrunSilAsync(int kullaniciId, int sepetUrunId);
    Task BosaltAsync(int kullaniciId);
}

public class SepetService(
    IRepository<Sepet> sepetRepo,
    IRepository<SepetUrunu> urunRepo,
    IRepository<Cicek> cicekRepo) : ISepetService
{
    private async Task<Sepet> AktifSepetAsync(int kullaniciId)
    {
        var sepet = await sepetRepo.Sorgu()
            .Include(s => s.Urunler).ThenInclude(u => u.Cicek)
            .FirstOrDefaultAsync(s => s.KullaniciId == kullaniciId && s.Aktif);

        if (sepet == null)
        {
            sepet = new Sepet { KullaniciId = kullaniciId };
            await sepetRepo.EkleAsync(sepet);
            await sepetRepo.KaydetAsync();
        }
        return sepet;
    }

    private static SepetDto Esle(Sepet s)
    {
        var urunler = s.Urunler
            .Select(u => new SepetUrunDto(u.Id, u.CicekId, u.Cicek.Ad, u.Cicek.Fiyat, u.Adet, u.Cicek.Fiyat * u.Adet))
            .ToList();
        return new SepetDto(s.Id, urunler, urunler.Sum(x => x.AraToplam));
    }

    private static void StokKontrol(Cicek cicek, int istenenAdet)
    {
        if ((cicek.Stok?.Miktar ?? 0) < istenenAdet)
            throw new IsHatasi($"'{cicek.Ad}' için yeterli stok yok.");
    }

    public async Task<SepetDto> GetirAsync(int kullaniciId) => Esle(await AktifSepetAsync(kullaniciId));

    public async Task<List<SepetUrunDto>> UrunleriListeleAsync(int kullaniciId) =>
        Esle(await AktifSepetAsync(kullaniciId)).Urunler;

    public async Task<SepetDto> UrunEkleAsync(int kullaniciId, SepeteEkleDto dto)
    {
        if (dto.Adet <= 0) throw new IsHatasi("Adet en az 1 olmalıdır.");
        var cicek = await cicekRepo.Sorgu().Include(c => c.Stok).FirstOrDefaultAsync(c => c.Id == dto.CicekId)
                    ?? throw new BulunamadiHatasi("Çiçek bulunamadı.");
        if (!cicek.Aktif) throw new IsHatasi("Bu ürün şu anda satışta değil.");

        var sepet = await AktifSepetAsync(kullaniciId);
        var mevcut = sepet.Urunler.FirstOrDefault(u => u.CicekId == dto.CicekId);
        var yeniAdet = (mevcut?.Adet ?? 0) + dto.Adet;
        StokKontrol(cicek, yeniAdet);

        if (mevcut != null) mevcut.Adet = yeniAdet;
        else await urunRepo.EkleAsync(new SepetUrunu { SepetId = sepet.Id, CicekId = dto.CicekId, Adet = dto.Adet });

        await urunRepo.KaydetAsync();
        return Esle(await AktifSepetAsync(kullaniciId));
    }

    public async Task<SepetDto> AdetGuncelleAsync(int kullaniciId, int sepetUrunId, int adet)
    {
        if (adet <= 0) throw new IsHatasi("Adet en az 1 olmalıdır (kaldırmak için silme kullanın).");
        var sepet = await AktifSepetAsync(kullaniciId);
        var urun = sepet.Urunler.FirstOrDefault(u => u.Id == sepetUrunId)
                   ?? throw new BulunamadiHatasi("Sepet ürünü bulunamadı.");
        var cicek = await cicekRepo.Sorgu().Include(c => c.Stok).FirstAsync(c => c.Id == urun.CicekId);
        StokKontrol(cicek, adet);
        urun.Adet = adet;
        await urunRepo.KaydetAsync();
        return Esle(await AktifSepetAsync(kullaniciId));
    }

    public async Task<SepetDto> UrunSilAsync(int kullaniciId, int sepetUrunId)
    {
        var sepet = await AktifSepetAsync(kullaniciId);
        var urun = sepet.Urunler.FirstOrDefault(u => u.Id == sepetUrunId)
                   ?? throw new BulunamadiHatasi("Sepet ürünü bulunamadı.");
        urunRepo.Sil(urun);
        await urunRepo.KaydetAsync();
        return Esle(await AktifSepetAsync(kullaniciId));
    }

    public async Task BosaltAsync(int kullaniciId)
    {
        var sepet = await AktifSepetAsync(kullaniciId);
        foreach (var u in sepet.Urunler.ToList()) urunRepo.Sil(u);
        await urunRepo.KaydetAsync();
    }
}
