using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoriController(IFavoriService servis) : ControllerBase
{

    
    [HttpGet]
    public async Task<IActionResult> Listele() => Ok(await servis.ListeleAsync(User.KullaniciId()));

    [HttpPost("{cicekId:int}")]
    public async Task<IActionResult> Ekle(int cicekId) => Ok(await servis.EkleAsync(User.KullaniciId(), cicekId));

    [HttpDelete("{cicekId:int}")]
    public async Task<IActionResult> Sil(int cicekId)
    {
        await servis.SilAsync(User.KullaniciId(), cicekId);
        return NoContent();
    }
}
