using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface IFavoriService
{
    Task<List<FavoriDto>> ListeleAsync(int kullaniciId);
    Task<FavoriDto> EkleAsync(int kullaniciId, int cicekId);
    Task SilAsync(int kullaniciId, int cicekId);
}

public class FavoriService(IRepository<Favori> repo, IRepository<Cicek> cicekRepo) : IFavoriService
{
    private static IQueryable<FavoriDto> Projeksiyon(IQueryable<Favori> q) =>
        q.Select(f => new FavoriDto(f.Id, f.CicekId, f.Cicek.Ad, f.Cicek.Fiyat));

    public async Task<List<FavoriDto>> ListeleAsync(int kullaniciId) =>
        await Projeksiyon(repo.Sorgu().Where(f => f.KullaniciId == kullaniciId).OrderBy(f => f.Id)).ToListAsync();

    public async Task<FavoriDto> EkleAsync(int kullaniciId, int cicekId)
    {
        if (!await cicekRepo.Sorgu().AnyAsync(c => c.Id == cicekId)) throw new BulunamadiHatasi("Çiçek bulunamadı.");
        if (await repo.Sorgu().AnyAsync(f => f.KullaniciId == kullaniciId && f.CicekId == cicekId))
            throw new IsHatasi("Bu çiçek zaten favorilerinizde.");

        var f = new Favori { KullaniciId = kullaniciId, CicekId = cicekId };
        await repo.EkleAsync(f);
        await repo.KaydetAsync();
        return await Projeksiyon(repo.Sorgu().Where(x => x.Id == f.Id)).FirstAsync();
    }

    public async Task SilAsync(int kullaniciId, int cicekId)
    {
        var f = await repo.Sorgu().FirstOrDefaultAsync(x => x.KullaniciId == kullaniciId && x.CicekId == cicekId)
                ?? throw new BulunamadiHatasi("Favori bulunamadı.");
        repo.Sil(f);
        await repo.KaydetAsync();
    }
}
