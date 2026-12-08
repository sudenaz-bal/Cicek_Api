using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface IKullaniciService
{
    Task<List<KullaniciDto>> ListeleAsync();
    Task<KullaniciDto> GetirAsync(int id);
    Task<KullaniciDto> ProfilGuncelleAsync(int id, ProfilGuncelleDto dto);
    Task<KullaniciDto> RolDegistirAsync(int id, string rol);
    Task SilAsync(int id, int islemYapanId);
}

public class KullaniciService(IRepository<Kullanici> repo) : IKullaniciService
{
    private static KullaniciDto Esle(Kullanici k) =>
        new(k.Id, k.Ad, k.Soyad, k.Email, k.Telefon, k.Rol, k.KayitTarihi);

    public async Task<List<KullaniciDto>> ListeleAsync() =>
        await repo.Sorgu().OrderBy(k => k.Id)
            .Select(k => new KullaniciDto(k.Id, k.Ad, k.Soyad, k.Email, k.Telefon, k.Rol, k.KayitTarihi))
            .ToListAsync();

    public async Task<KullaniciDto> GetirAsync(int id)
    {
        var k = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Kullanıcı bulunamadı.");
        return Esle(k);
    }

    public async Task<KullaniciDto> ProfilGuncelleAsync(int id, ProfilGuncelleDto dto)
    {
        var k = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Kullanıcı bulunamadı.");
        if (string.IsNullOrWhiteSpace(dto.Ad) || string.IsNullOrWhiteSpace(dto.Soyad))
            throw new IsHatasi("Ad ve soyad zorunludur.");
        k.Ad = dto.Ad.Trim();
        k.Soyad = dto.Soyad.Trim();
        k.Telefon = dto.Telefon;
        await repo.KaydetAsync();
        return Esle(k);
    }

    public async Task<KullaniciDto> RolDegistirAsync(int id, string rol)
    {
        if (rol != "Admin" && rol != "Musteri") throw new IsHatasi("Rol 'Admin' veya 'Musteri' olmalıdır.");
        var k = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Kullanıcı bulunamadı.");
        k.Rol = rol;
        await repo.KaydetAsync();
        return Esle(k);
    }

    public async Task SilAsync(int id, int islemYapanId)
    {
        if (id == islemYapanId) throw new IsHatasi("Kendi hesabınızı silemezsiniz.");
        var k = await repo.Sorgu().Include(x => x.Siparisler).FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new BulunamadiHatasi("Kullanıcı bulunamadı.");
        if (k.Siparisler.Count > 0) throw new IsHatasi("Siparişi olan kullanıcı silinemez.");
        repo.Sil(k);
        await repo.KaydetAsync();
    }
}
