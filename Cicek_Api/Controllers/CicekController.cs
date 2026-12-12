using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CicekController(ICicekService servis) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] CicekFiltreDto filtre) =>
        Ok(await servis.ListeleAsync(filtre, User.AdminMi()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id) => Ok(await servis.GetirAsync(id));

    [HttpGet("bakim-secenekleri")]
    public IActionResult BakimSecenekleri() => Ok(new
    {
        isikIhtiyaci = new[] { "Az", "Orta", "Çok" },
        sulamaSikligi = new[] { "Az", "Orta", "Çok" },
        bakimZorlugu = new[] { "Kolay", "Orta", "Zor" }
    });

    [HttpPost]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Ekle(CicekKaydetDto dto) => Ok(await servis.EkleAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Guncelle(int id, CicekKaydetDto dto) => Ok(await servis.GuncelleAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Sil(int id)
    {
        await servis.SilAsync(id);
        return NoContent();
    }
}
