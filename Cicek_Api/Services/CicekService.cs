using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Services;

public interface ICicekService
{
    Task<List<CicekDto>> ListeleAsync(CicekFiltreDto filtre, bool pasifleriDeGoster);
    Task<CicekDto> GetirAsync(int id);
    Task<CicekDto> EkleAsync(CicekKaydetDto dto);
    Task<CicekDto> GuncelleAsync(int id, CicekKaydetDto dto);
    Task SilAsync(int id);
}

public class CicekService(
    IRepository<Cicek> repo,
    IRepository<Kategori> kategoriRepo,
    IRepository<SiparisDetay> detayRepo) : ICicekService
{
    private static readonly string[] Seviye = { "Az", "Orta", "Çok" };
    private static readonly string[] Zorluk = { "Kolay", "Orta", "Zor" };

    private static IQueryable<CicekDto> Projeksiyon(IQueryable<Cicek> q) =>
        q.Select(c => new CicekDto(c.Id, c.Ad, c.Aciklama, c.Fiyat, c.ResimUrl, c.KategoriId, c.Kategori.Ad,
            c.IsikIhtiyaci, c.SulamaSikligi, c.BakimZorlugu, c.Aktif, c.Stok != null ? c.Stok.Miktar : 0));

    public async Task<List<CicekDto>> ListeleAsync(CicekFiltreDto f, bool pasifleriDeGoster)
    {
        var q = repo.Sorgu();
        if (!pasifleriDeGoster) q = q.Where(c => c.Aktif);

        if (!string.IsNullOrWhiteSpace(f.Arama))
        {
            var arama = f.Arama.Trim();
            q = q.Where(c => c.Ad.Contains(arama) || (c.Aciklama != null && c.Aciklama.Contains(arama)));
        }
        if (f.KategoriId.HasValue)
        {
            var kid = f.KategoriId.Value;
            q = q.Where(c => c.KategoriId == kid);
        }
        if (!string.IsNullOrWhiteSpace(f.IsikIhtiyaci))
        {
            var isik = f.IsikIhtiyaci.Trim();
            q = q.Where(c => c.IsikIhtiyaci == isik);
        }
        if (!string.IsNullOrWhiteSpace(f.SulamaSikligi))
        {
            var sulama = f.SulamaSikligi.Trim();
            q = q.Where(c => c.SulamaSikligi == sulama);
        }
        if (!string.IsNullOrWhiteSpace(f.BakimZorlugu))
        {
            var bakim = f.BakimZorlugu.Trim();
            q = q.Where(c => c.BakimZorlugu == bakim);
        }
        if (f.MinFiyat.HasValue)
        {
            var min = f.MinFiyat.Value;
            q = q.Where(c => c.Fiyat >= min);
        }
        if (f.MaxFiyat.HasValue)
        {
            var max = f.MaxFiyat.Value;
            q = q.Where(c => c.Fiyat <= max);
        }

        return await Projeksiyon(q.OrderBy(c => c.Ad)).ToListAsync();
    }

    public async Task<CicekDto> GetirAsync(int id) =>
        await Projeksiyon(repo.Sorgu().Where(c => c.Id == id)).FirstOrDefaultAsync()
        ?? throw new BulunamadiHatasi("Çiçek bulunamadı.");

    private async Task DogrulaAsync(CicekKaydetDto d)
    {
        if (string.IsNullOrWhiteSpace(d.Ad)) throw new IsHatasi("Çiçek adı zorunludur.");
        if (d.Fiyat <= 0) throw new IsHatasi("Fiyat sıfırdan büyük olmalıdır.");
        if (d.BaslangicStok < 0) throw new IsHatasi("Stok negatif olamaz.");
        if (!Seviye.Contains(d.IsikIhtiyaci)) throw new IsHatasi("IsikIhtiyaci: Az, Orta veya Çok olmalıdır.");
        if (!Seviye.Contains(d.SulamaSikligi)) throw new IsHatasi("SulamaSikligi: Az, Orta veya Çok olmalıdır.");
        if (!Zorluk.Contains(d.BakimZorlugu)) throw new IsHatasi("BakimZorlugu: Kolay, Orta veya Zor olmalıdır.");
        if (!await kategoriRepo.Sorgu().AnyAsync(k => k.Id == d.KategoriId))
            throw new BulunamadiHatasi("Kategori bulunamadı.");
    }

    public async Task<CicekDto> EkleAsync(CicekKaydetDto d)
    {
        await DogrulaAsync(d);
        var c = new Cicek
        {
            Ad = d.Ad.Trim(),
            Aciklama = d.Aciklama,
            Fiyat = d.Fiyat,
            ResimUrl = d.ResimUrl,
            KategoriId = d.KategoriId,
            IsikIhtiyaci = d.IsikIhtiyaci,
            SulamaSikligi = d.SulamaSikligi,
            BakimZorlugu = d.BakimZorlugu,
            Aktif = d.Aktif,
            Stok = new Stok { Miktar = d.BaslangicStok }
        };
        await repo.EkleAsync(c);
        await repo.KaydetAsync();
        return await GetirAsync(c.Id);
    }

    public async Task<CicekDto> GuncelleAsync(int id, CicekKaydetDto d)
    {
        await DogrulaAsync(d);
        var c = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Çiçek bulunamadı.");
        c.Ad = d.Ad.Trim();
        c.Aciklama = d.Aciklama;
        c.Fiyat = d.Fiyat;
        c.ResimUrl = d.ResimUrl;
        c.KategoriId = d.KategoriId;
        c.IsikIhtiyaci = d.IsikIhtiyaci;
        c.SulamaSikligi = d.SulamaSikligi;
        c.BakimZorlugu = d.BakimZorlugu;
        c.Aktif = d.Aktif;
        await repo.KaydetAsync();
        return await GetirAsync(id);
    }

    public async Task SilAsync(int id)
    {
        var c = await repo.GetirAsync(id) ?? throw new BulunamadiHatasi("Çiçek bulunamadı.");
        if (await detayRepo.Sorgu().AnyAsync(d => d.CicekId == id))
            throw new IsHatasi("Siparişlerde kullanıldığı için silinemez; bunun yerine pasif yapın (Aktif = false).");
        repo.Sil(c);
        await repo.KaydetAsync();
    }
}
