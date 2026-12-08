using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface IYorumService
{
    Task<List<YorumDto>> CicekYorumlariAsync(int cicekId);
    Task<YorumDto> EkleAsync(int kullaniciId, YorumKaydetDto dto);
    Task<YorumDto> GuncelleAsync(int id, int kullaniciId, YorumGuncelleDto dto);
    Task SilAsync(int id, int kullaniciId, bool admin);
}

public class YorumService(IRepository<Yorum> repo, IRepository<Cicek> cicekRepo) : IYorumService
{
    private static IQueryable<YorumDto> Projeksiyon(IQueryable<Yorum> q) =>
        q.Select(y => new YorumDto(y.Id, y.KullaniciId, y.Kullanici.Ad + " " + y.Kullanici.Soyad,
            y.CicekId, y.Puan, y.Metin, y.Tarih));

    private async Task<YorumDto> GetirAsync(int id) =>
        await Projeksiyon(repo.Sorgu().Where(y => y.Id == id)).FirstAsync();

    public async Task<List<YorumDto>> CicekYorumlariAsync(int cicekId) =>
        await Projeksiyon(repo.Sorgu().Where(y => y.CicekId == cicekId).OrderByDescending(y => y.Tarih)).ToListAsync();

    public async Task<YorumDto> EkleAsync(int kullaniciId, YorumKaydetDto dto)
    {
        if (dto.Puan < 1 || dto.Puan > 5) throw new IsHatasi("Puan 1 ile 5 arasında olmalıdır.");
        if (!await cicekRepo.Sorgu().AnyAsync(c => c.Id == dto.CicekId)) throw new BulunamadiHatasi("Çiçek bulunamadı.");
        if (await repo.Sorgu().AnyAsync(y => y.KullaniciId == kullaniciId && y.CicekId == dto.CicekId))
            throw new IsHatasi("Bu çiçeğe zaten yorum yaptınız; güncelleyebilirsiniz.");

        var y = new Yorum { KullaniciId = kullaniciId, CicekId = dto.CicekId, Puan = dto.Puan, Metin = dto.Metin };
        await repo.EkleAsync(y);
        await repo.KaydetAsync();
        return await GetirAsync(y.Id);
    }

    public async Task<YorumDto> GuncelleAsync(int id, int kullaniciId, YorumGuncelleDto dto)
    {
        if (dto.Puan < 1 || dto.Puan > 5) throw new IsHatasi("Puan 1 ile 5 arasında olmalıdır.");
        var y = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Yorum bulunamadı.");
        if (y.KullaniciId != kullaniciId) throw new BulunamadiHatasi("Yorum bulunamadı.");
        y.Puan = dto.Puan;
        y.Metin = dto.Metin;
        await repo.KaydetAsync();
        return await GetirAsync(id);
    }

    public async Task SilAsync(int id, int kullaniciId, bool admin)
    {
        var y = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Yorum bulunamadı.");
        if (!admin && y.KullaniciId != kullaniciId) throw new BulunamadiHatasi("Yorum bulunamadı.");
        repo.Sil(y);
        await repo.KaydetAsync();
    }
}
