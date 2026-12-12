using System.Text;
using Cicek_Api.Data;
using Cicek_Api.Repositories;
using Cicek_Api.Services;
using Cicek_Api.Yardimcilar;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CicekDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("CicekBaglanti")));


builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IKullaniciService, KullaniciService>();
builder.Services.AddScoped<IKategoriService, KategoriService>();
builder.Services.AddScoped<ICicekService, CicekService>();
builder.Services.AddScoped<IStokService, StokService>();
builder.Services.AddScoped<ISepetService, SepetService>();
builder.Services.AddScoped<ISiparisService, SiparisService>();
builder.Services.AddScoped<IYorumService, YorumService>();
builder.Services.AddScoped<IFavoriService, FavoriService>();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            RoleClaimType = "role",
            NameClaimType = "email",
            ClockSkew = TimeSpan.Zero
        };

var yonetimErisimi = (builder.Configuration["Guvenlik:YonetimErisimi"] ?? "GirisYapan").Trim().ToLowerInvariant();
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("Yonetim", p =>
    {
        switch (yonetimErisimi)
        {
            case "herkes": p.RequireAssertion(_ => true); break;   
            case "admin": p.RequireRole("Admin"); break;          
            default: p.RequireAuthenticatedUser(); break;          
        }
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Cicek_Api", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Giriş yapınca dönen token'ı yapıştırın (başına Bearer yazmayın)."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CicekDbContext>();
    db.Database.EnsureCreated();
    VeriBaslatici.Baslat(db);
}

app.UseMiddleware<HataYakalamaMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c => c.EnablePersistAuthorization());

app.UseHttpsRedirection();


app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();
