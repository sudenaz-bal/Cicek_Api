using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SiparisController(ISiparisService servis) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Olustur(SiparisOlusturDto dto) =>
        Ok(await servis.OlusturAsync(User.KullaniciId(), dto));

    [HttpGet("benim")]
    [Authorize]
    public async Task<IActionResult> Benim() => Ok(await servis.BenimSiparislerimAsync(User.KullaniciId()));

    [HttpGet("tumu")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Tumu() => Ok(await servis.TumSiparislerAsync());

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Getir(int id) =>
        Ok(await servis.GetirAsync(id, User.KullaniciId(), User.AdminMi()));

    [HttpPut("{id:int}/durum")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> DurumGuncelle(int id, DurumGuncelleDto dto) =>
        Ok(await servis.DurumGuncelleAsync(id, dto.Durum));
}
