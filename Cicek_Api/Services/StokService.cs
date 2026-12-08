using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface IStokService
{
    Task<List<StokDto>> ListeleAsync();
    Task<StokDto> CiceGoreGetirAsync(int cicekId);
    Task<List<StokDto>> DusukStokAsync(int esik);
    Task<StokDto> GuncelleAsync(int cicekId, int miktar);
}

public class StokService(IRepository<Stok> repo) : IStokService
{
    private static IQueryable<StokDto> Projeksiyon(IQueryable<Stok> q) =>
        q.Select(s => new StokDto(s.Id, s.CicekId, s.Cicek.Ad, s.Miktar, s.SonGuncelleme));

    public async Task<List<StokDto>> ListeleAsync() =>
        await Projeksiyon(repo.Sorgu().OrderBy(s => s.CicekId)).ToListAsync();

    public async Task<StokDto> CiceGoreGetirAsync(int cicekId) =>
        await Projeksiyon(repo.Sorgu().Where(s => s.CicekId == cicekId)).FirstOrDefaultAsync()
        ?? throw new BulunamadiHatasi("Bu çiçeğe ait stok kaydı bulunamadı.");

    public async Task<List<StokDto>> DusukStokAsync(int esik) =>
        await Projeksiyon(repo.Sorgu().Where(s => s.Miktar <= esik).OrderBy(s => s.Miktar)).ToListAsync();

    public async Task<StokDto> GuncelleAsync(int cicekId, int miktar)
    {
        if (miktar < 0) throw new IsHatasi("Stok negatif olamaz.");
        var s = await repo.Sorgu().FirstOrDefaultAsync(x => x.CicekId == cicekId)
                ?? throw new BulunamadiHatasi("Bu çiçeğe ait stok kaydı bulunamadı.");
        s.Miktar = miktar;
        s.SonGuncelleme = DateTime.UtcNow;
        await repo.KaydetAsync();
        return await CiceGoreGetirAsync(cicekId);
    }
}
