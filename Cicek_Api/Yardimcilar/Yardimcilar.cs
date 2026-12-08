using System.Security.Claims;
using System.Security.Cryptography;

namespace Cicek_Api.Yardimcilar;

public class IsHatasi(string mesaj) : Exception(mesaj);
public class BulunamadiHatasi(string mesaj) : Exception(mesaj);
public class YetkisizHatasi(string mesaj) : Exception(mesaj);

public class HataYakalamaMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BulunamadiHatasi ex) { await Yaz(context, 404, ex.Message); }
        catch (YetkisizHatasi ex) { await Yaz(context, 401, ex.Message); }
        catch (IsHatasi ex) { await Yaz(context, 400, ex.Message); }
    }

    private static async Task Yaz(HttpContext context, int kod, string mesaj)
    {
        context.Response.StatusCode = kod;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { hata = mesaj });
    }
}

public static class SifreYardimci
{
    public static string Hashle(string sifre)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(sifre, salt, 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
    }

    public static bool Dogrula(string sifre, string kayit)
    {
        var parcalar = kayit.Split('.');
        if (parcalar.Length != 2) return false;
        var salt = Convert.FromBase64String(parcalar[0]);
        var beklenen = Convert.FromBase64String(parcalar[1]);
        var hash = Rfc2898DeriveBytes.Pbkdf2(sifre, salt, 100000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, beklenen);
    }
}

public static class KullaniciYardimci
{
    public static int KullaniciId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirst("id")?.Value, out var id) ? id : 0;

    public static bool AdminMi(this ClaimsPrincipal user) => user.IsInRole("Admin");
}
