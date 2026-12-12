using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KullaniciController(IKullaniciService servis) : ControllerBase
{
    [HttpGet("profil")]
    [Authorize]
    public async Task<IActionResult> Profil() => Ok(await servis.GetirAsync(User.KullaniciId()));

    [HttpPut("profil")]
    [Authorize]
    public async Task<IActionResult> ProfilGuncelle(ProfilGuncelleDto dto) =>
        Ok(await servis.ProfilGuncelleAsync(User.KullaniciId(), dto));

    [HttpGet]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Listele() => Ok(await servis.ListeleAsync());

    [HttpGet("{id:int}")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Getir(int id) => Ok(await servis.GetirAsync(id));

    [HttpPut("{id:int}/rol")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> RolDegistir(int id, RolDegistirDto dto) =>
        Ok(await servis.RolDegistirAsync(id, dto.Rol));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "Yonetim")]
    public async Task<IActionResult> Sil(int id)
    {
        await servis.SilAsync(id, User.KullaniciId());
        return NoContent();
    }
}
