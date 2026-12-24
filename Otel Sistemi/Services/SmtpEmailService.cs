using System.Net;
using System.Net.Mail;
using Otel_Sistemi.DTOs.Rezervasyon;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<(bool Gonderildi, string DurumMesaji)> SendRezervasyonOnayEmailAsync(RezervasyonDetayDto rezervasyon)
    {
        var emailSection = _configuration.GetSection("Email");
        var enabled = emailSection.GetValue<bool>("Enabled");
        var host = emailSection["Host"];
        var port = emailSection.GetValue<int?>("Port") ?? 587;
        var enableSsl = emailSection.GetValue<bool?>("EnableSsl") ?? true;
        var username = emailSection["Username"];
        var password = emailSection["Password"];
        var fromEmail = emailSection["FromEmail"];
        var fromName = emailSection["FromName"] ?? "Otel Rezervasyon Sistemi";

        if (!enabled || string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(fromEmail))
        {
            _logger.LogInformation(
                "E-posta bildirimi simüle edildi (Email:Enabled=false). Alıcı: {Eposta}, Rezervasyon Kodu: {Kod}",
                rezervasyon.MisafirEposta,
                rezervasyon.RezervasyonKodu);

            return (false, "SMTP aktif değil (Email:Enabled=false); rezervasyon onaylandı ve e-posta bildirimi simüle edildi.");
        }

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(fromEmail, fromName),
                Subject = $"Rezervasyon Onayı - {rezervasyon.RezervasyonKodu}",
                IsBodyHtml = true,
                Body = BuildHtmlBody(rezervasyon)
            };
            message.To.Add(rezervasyon.MisafirEposta);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                Timeout = 10000
            };

            if (!string.IsNullOrWhiteSpace(username))
            {
                client.Credentials = new NetworkCredential(username, password);
            }

            await client.SendMailAsync(message);

            _logger.LogInformation(
                "Rezervasyon onay e-postası gönderildi. Alıcı: {Eposta}, Kod: {Kod}",
                rezervasyon.MisafirEposta,
                rezervasyon.RezervasyonKodu);

            return (true, $"Onay e-postası {rezervasyon.MisafirEposta} adresine gönderildi.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Rezervasyon ({Kod}) onaylandı ancak e-posta gönderilemedi: {Message}",
                rezervasyon.RezervasyonKodu,
                ex.Message);

            return (false, $"Rezervasyon onaylandı ancak e-posta gönderilemedi: {ex.Message}");
        }
    }

    private static string BuildHtmlBody(RezervasyonDetayDto r)
    {
        var misafir = WebUtility.HtmlEncode(r.MisafirAdSoyad);
        var kod = WebUtility.HtmlEncode(r.RezervasyonKodu);
        var odaNo = WebUtility.HtmlEncode(r.OdaNo);
        var tipAdi = WebUtility.HtmlEncode(r.TipAdi);

        return $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 24px;">
                <h2 style="color: #1a56db; margin-top: 0;">Rezervasyonunuz Onaylandı</h2>
                <p>Sayın <strong>{misafir}</strong>,</p>
                <p>Otel rezervasyonunuz başarıyla onaylanmıştır. Detaylar aşağıdadır:</p>
                <table style="width: 100%; border-collapse: collapse; margin: 16px 0;">
                    <tr><td style="padding: 8px; border-bottom: 1px solid #eee;"><strong>Rezervasyon Kodu</strong></td><td style="padding: 8px; border-bottom: 1px solid #eee;">{kod}</td></tr>
                    <tr><td style="padding: 8px; border-bottom: 1px solid #eee;"><strong>Oda</strong></td><td style="padding: 8px; border-bottom: 1px solid #eee;">Oda {odaNo} ({tipAdi})</td></tr>
                    <tr><td style="padding: 8px; border-bottom: 1px solid #eee;"><strong>Giriş Tarihi</strong></td><td style="padding: 8px; border-bottom: 1px solid #eee;">{r.GirisTarihi:dd.MM.yyyy}</td></tr>
                    <tr><td style="padding: 8px; border-bottom: 1px solid #eee;"><strong>Çıkış Tarihi</strong></td><td style="padding: 8px; border-bottom: 1px solid #eee;">{r.CikisTarihi:dd.MM.yyyy}</td></tr>
                    <tr><td style="padding: 8px; border-bottom: 1px solid #eee;"><strong>Kişi Sayısı</strong></td><td style="padding: 8px; border-bottom: 1px solid #eee;">{r.KisiSayisi}</td></tr>
                    <tr><td style="padding: 8px;"><strong>Tahmini Oda Tutarı</strong></td><td style="padding: 8px;"><strong>{r.TahminiOdaUcreti:N2} TL</strong></td></tr>
                </table>
                <p style="color: #555; font-size: 13px;">İyi konaklamalar dileriz.<br/>Otel Rezervasyon ve Konaklama Yönetim Sistemi</p>
            </div>
            """;
    }
}
