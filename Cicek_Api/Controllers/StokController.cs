using Cicek_Api.DTOs;
using Cicek_Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cicek_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Yonetim")]
public class StokController(IStokService servis) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele() => Ok(await servis.ListeleAsync());

    [HttpGet("cicek/{cicekId:int}")]
    public async Task<IActionResult> CiceGoreGetir(int cicekId) => Ok(await servis.CiceGoreGetirAsync(cicekId));

    [HttpGet("dusuk")]
    public async Task<IActionResult> DusukStok([FromQuery] int esik = 5) => Ok(await servis.DusukStokAsync(esik));

    [HttpPut("cicek/{cicekId:int}")]
    public async Task<IActionResult> Guncelle(int cicekId, StokGuncelleDto dto) =>
        Ok(await servis.GuncelleAsync(cicekId, dto.Miktar));
}
