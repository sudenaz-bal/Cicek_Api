using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SiparisDetayController(ISiparisService servis) : ControllerBase
{
    [HttpGet("siparis/{siparisId:int}")]
    public async Task<IActionResult> SiparisDetaylari(int siparisId) =>
        Ok(await servis.DetaylariGetirAsync(siparisId, User.KullaniciId(), User.AdminMi()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id) =>
        Ok(await servis.DetayGetirAsync(id, User.KullaniciId(), User.AdminMi()));
}
