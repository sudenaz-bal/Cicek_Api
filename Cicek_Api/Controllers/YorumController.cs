using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class YorumController(IYorumService servis) : ControllerBase
{
    [HttpGet("cicek/{cicekId:int}")]
    public async Task<IActionResult> CicekYorumlari(int cicekId) => Ok(await servis.CicekYorumlariAsync(cicekId));

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Ekle(YorumKaydetDto dto) => Ok(await servis.EkleAsync(User.KullaniciId(), dto));

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Guncelle(int id, YorumGuncelleDto dto) =>
        Ok(await servis.GuncelleAsync(id, User.KullaniciId(), dto));

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Sil(int id)
    {
        await servis.SilAsync(id, User.KullaniciId(), User.AdminMi());
        return NoContent();
    }
}
