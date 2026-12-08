using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SepetUrunController(ISepetService servis) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele() => Ok(await servis.UrunleriListeleAsync(User.KullaniciId()));

    [HttpPost]
    public async Task<IActionResult> Ekle(SepeteEkleDto dto) => Ok(await servis.UrunEkleAsync(User.KullaniciId(), dto));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AdetGuncelle(int id, AdetGuncelleDto dto) =>
        Ok(await servis.AdetGuncelleAsync(User.KullaniciId(), id, dto.Adet));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id) => Ok(await servis.UrunSilAsync(User.KullaniciId(), id));
}
