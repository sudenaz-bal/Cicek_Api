using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService servis) : ControllerBase
{
    [HttpPost("kayit")]
    public async Task<IActionResult> KayitOl(KayitDto dto) => Ok(await servis.KayitOlAsync(dto));

    [HttpPost("giris")]
    public async Task<IActionResult> GirisYap(GirisDto dto) => Ok(await servis.GirisYapAsync(dto));
}
