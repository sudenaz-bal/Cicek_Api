using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KategoriController(IKategoriService servis) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele() => Ok(await servis.ListeleAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id) => Ok(await servis.GetirAsync(id));

    [HttpPost]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Ekle(KategoriKaydetDto dto) => Ok(await servis.EkleAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Guncelle(int id, KategoriKaydetDto dto) => Ok(await servis.GuncelleAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Sil(int id)
    {
        await servis.SilAsync(id);
        return NoContent();
    }
}
