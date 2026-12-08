using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Cicek_Api.DTOs;
using Cicek_Api.Entities;
using Cicek_Api.Repositories;
using Cicek_Api.Yardimcilar;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Cicek_Api.Services;

public interface IAuthService
{
    Task<TokenDto> KayitOlAsync(KayitDto dto);
    Task<TokenDto> GirisYapAsync(GirisDto dto);
}

public class AuthService(IRepository<Kullanici> repo, IConfiguration config) : IAuthService
{
    public async Task<TokenDto> KayitOlAsync(KayitDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(dto.Ad) || string.IsNullOrWhiteSpace(dto.Soyad))
            throw new IsHatasi("Ad ve soyad zorunludur.");
        if (!email.Contains('@')) throw new IsHatasi("Geçerli bir e-posta giriniz.");
        if (dto.Sifre.Length < 6) throw new IsHatasi("Şifre en az 6 karakter olmalıdır.");
        if (await repo.Sorgu().AnyAsync(k => k.Email == email))
            throw new IsHatasi("Bu e-posta ile zaten kayıt var.");

        var kullanici = new Kullanici
        {
            Ad = dto.Ad.Trim(),
            Soyad = dto.Soyad.Trim(),
            Email = email,
            Telefon = dto.Telefon,
            SifreHash = SifreYardimci.Hashle(dto.Sifre),
            Rol = "Musteri"
        };
        await repo.EkleAsync(kullanici);
        await repo.KaydetAsync();
        return TokenOlustur(kullanici);
    }

    public async Task<TokenDto> GirisYapAsync(GirisDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var kullanici = await repo.Sorgu().FirstOrDefaultAsync(k => k.Email == email);
        if (kullanici == null || !SifreYardimci.Dogrula(dto.Sifre, kullanici.SifreHash))
            throw new YetkisizHatasi("E-posta veya şifre hatalı.");
        return TokenOlustur(kullanici);
    }

    private TokenDto TokenOlustur(Kullanici k)
    {
        var anahtar = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var imza = new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim("id", k.Id.ToString()),
            new Claim("email", k.Email),
            new Claim("role", k.Rol)
        };
        var sure = int.Parse(config["Jwt:SureDakika"] ?? "120");
        var token = new JwtSecurityToken(
            config["Jwt:Issuer"], config["Jwt:Audience"], claims,
            expires: DateTime.UtcNow.AddMinutes(sure), signingCredentials: imza);
        return new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), k.Ad, k.Email, k.Rol);
    }
}
