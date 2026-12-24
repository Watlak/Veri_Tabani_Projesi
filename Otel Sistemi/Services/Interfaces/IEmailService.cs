using Otel_Sistemi.DTOs.Rezervasyon;

namespace Otel_Sistemi.Services.Interfaces;

public interface IEmailService
{
    Task<(bool Gonderildi, string DurumMesaji)> SendRezervasyonOnayEmailAsync(RezervasyonDetayDto rezervasyon);
}
