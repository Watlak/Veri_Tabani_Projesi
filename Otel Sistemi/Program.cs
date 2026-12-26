using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Otel_Sistemi.Components;
using Otel_Sistemi.Data;
using Otel_Sistemi.Frontend;
using Otel_Sistemi.Middleware;
using Otel_Sistemi.Repositories;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services;
using Otel_Sistemi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App bileşenleri
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// REST API Controller desteği
builder.Services.AddControllers();

// Swagger / OpenAPI yapılandırması (JWT Bearer desteği ile)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Otel Rezervasyon ve Konaklama Yönetim Sistemi API",
        Version = "v1",
        Description = "Veritabanı Yönetim Sistemleri Projesi REST API"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Giriş sonrası alınan JWT token değerini giriniz."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// JWT Kimlik Doğrulama ve Rol Bazlı Yetkilendirme
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"]
    ?? throw new InvalidOperationException("Jwt:Key yapılandırması eksik.");

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Katmanlı Mimari Bağımlılık Kayıtları (DI)
builder.Services.AddSingleton<IDbConnectionFactory, MySqlConnectionFactory>();

builder.Services.AddScoped<IKullaniciRepository, KullaniciRepository>();
builder.Services.AddScoped<IOdaTipiRepository, OdaTipiRepository>();
builder.Services.AddScoped<IOdaRepository, OdaRepository>();
builder.Services.AddScoped<ISezonFiyatiRepository, SezonFiyatiRepository>();
builder.Services.AddScoped<IEkHizmetRepository, EkHizmetRepository>();
builder.Services.AddScoped<IPersonelRepository, PersonelRepository>();
builder.Services.AddScoped<ITemizlikKaydiRepository, TemizlikKaydiRepository>();
builder.Services.AddScoped<IMisafirRepository, MisafirRepository>();
builder.Services.AddScoped<IRezervasyonRepository, RezervasyonRepository>();
builder.Services.AddScoped<IKonaklamaRepository, KonaklamaRepository>();
builder.Services.AddScoped<IRaporRepository, RaporRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<IOdaTipiService, OdaTipiService>();
builder.Services.AddScoped<IOdaService, OdaService>();
builder.Services.AddScoped<ISezonFiyatiService, SezonFiyatiService>();
builder.Services.AddScoped<IEkHizmetService, EkHizmetService>();
builder.Services.AddScoped<IPersonelService, PersonelService>();
builder.Services.AddScoped<ITemizlikKaydiService, TemizlikKaydiService>();
builder.Services.AddScoped<IMisafirService, MisafirService>();
builder.Services.AddScoped<IRezervasyonService, RezervasyonService>();
builder.Services.AddScoped<IKonaklamaService, KonaklamaService>();
builder.Services.AddScoped<IRaporService, RaporService>();

// Frontend (Blazor Interactive Server) HTTP istemcisi ve oturum durumu
builder.Services.AddHttpClient("OtelApi")
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var handler = new HttpClientHandler();
        if (builder.Environment.IsDevelopment())
        {
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
        }
        return handler;
    });
builder.Services.AddScoped<AuthStateService>();
builder.Services.AddScoped<ApiClient>();

var app = builder.Build();

// API istekleri için merkezi hata yönetimi (MySQL trigger/SP/kısıt hataları dahil)
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Otel Sistemi API v1");
        options.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// API yanıtlarını (401/403/404) Blazor'un HTML /not-found sayfasına yönlendirmemek için yalnızca UI yollarına uygula
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api")
               && !context.Request.Path.StartsWithSegments("/swagger"),
    branch => branch.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapControllers();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
