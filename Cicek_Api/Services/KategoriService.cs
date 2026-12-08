using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface IKategoriService
{
    Task<List<KategoriDto>> ListeleAsync();
    Task<KategoriDto> GetirAsync(int id);
    Task<KategoriDto> EkleAsync(KategoriKaydetDto dto);
    Task<KategoriDto> GuncelleAsync(int id, KategoriKaydetDto dto);
    Task SilAsync(int id);
}

public class KategoriService(IRepository<Kategori> repo) : IKategoriService
{
    public async Task<List<KategoriDto>> ListeleAsync() =>
        await repo.Sorgu().OrderBy(k => k.Ad)
            .Select(k => new KategoriDto(k.Id, k.Ad, k.Aciklama, k.Cicekler.Count))
            .ToListAsync();

    public async Task<KategoriDto> GetirAsync(int id) =>
        await repo.Sorgu().Where(k => k.Id == id)
            .Select(k => new KategoriDto(k.Id, k.Ad, k.Aciklama, k.Cicekler.Count))
            .FirstOrDefaultAsync()
        ?? throw new BulunamadiHatasi("Kategori bulunamadı.");

    public async Task<KategoriDto> EkleAsync(KategoriKaydetDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Ad)) throw new IsHatasi("Kategori adı zorunludur.");
        var k = new Kategori { Ad = dto.Ad.Trim(), Aciklama = dto.Aciklama };
        await repo.EkleAsync(k);
        await repo.KaydetAsync();
        return new KategoriDto(k.Id, k.Ad, k.Aciklama, 0);
    }

    public async Task<KategoriDto> GuncelleAsync(int id, KategoriKaydetDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Ad)) throw new IsHatasi("Kategori adı zorunludur.");
        var k = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Kategori bulunamadı.");
        k.Ad = dto.Ad.Trim();
        k.Aciklama = dto.Aciklama;
        await repo.KaydetAsync();
        return await GetirAsync(id);
    }

    public async Task SilAsync(int id)
    {
        var k = await repo.Sorgu().Include(x => x.Cicekler).FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new BulunamadiHatasi("Kategori bulunamadı.");
        if (k.Cicekler.Count > 0)
            throw new IsHatasi("Bu kategoriye bağlı çiçekler var; önce onları silin veya başka kategoriye taşıyın.");
        repo.Sil(k);
        await repo.KaydetAsync();
    }
}
