using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SepetController(ISepetService servis) : ControllerBase
{
    //Guncellendi
    [HttpGet]
    public async Task<IActionResult> Getir() => Ok(await servis.GetirAsync(User.KullaniciId()));

    [HttpDelete]
    public async Task<IActionResult> Bosalt()
    {
        await servis.BosaltAsync(User.KullaniciId());
        return NoContent();
    }
}
