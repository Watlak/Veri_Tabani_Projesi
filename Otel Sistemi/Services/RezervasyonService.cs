using Otel_Sistemi.DTOs.Rezervasyon;
using Otel_Sistemi.Exceptions;
using Otel_Sistemi.Repositories.Interfaces;
using Otel_Sistemi.Services.Interfaces;

namespace Otel_Sistemi.Services;

public class RezervasyonService : IRezervasyonService
{
    private static readonly HashSet<string> GecerliDurumlar = new(StringComparer.OrdinalIgnoreCase)
    {
        "beklemede", "onayli", "iptal", "tamamlandi"
    };

    private readonly IRezervasyonRepository _rezervasyonRepository;
    private readonly IOdaRepository _odaRepository;
    private readonly IEmailService _emailService;

    public RezervasyonService(
        IRezervasyonRepository rezervasyonRepository,
        IOdaRepository odaRepository,
        IEmailService emailService)
    {
        _rezervasyonRepository = rezervasyonRepository;
        _odaRepository = odaRepository;
        _emailService = emailService;
    }

    public Task<IEnumerable<BosOdaDto>> GetBosOdalarAsync(
        DateTime girisTarihi,
        DateTime cikisTarihi,
        int? odaTipiId = null)
    {
        if (cikisTarihi.Date <= girisTarihi.Date)
        {
            throw new BusinessException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }

        return _rezervasyonRepository.GetBosOdalarAsync(girisTarihi, cikisTarihi, odaTipiId);
    }

    public Task<IEnumerable<RezervasyonDetayDto>> GetAllAsync(
        string? durum = null,
        int? misafirId = null,
        int? odaId = null,
        DateTime? baslangic = null,
        DateTime? bitis = null)
    {
        string? normalizedDurum = null;
        if (!string.IsNullOrWhiteSpace(durum))
        {
            normalizedDurum = durum.Trim().ToLowerInvariant();
            if (!GecerliDurumlar.Contains(normalizedDurum))
            {
                throw new BusinessException("Geçersiz rezervasyon durumu. Geçerli değerler: beklemede, onayli, iptal, tamamlandi.");
            }
        }

        return _rezervasyonRepository.GetAllAsync(normalizedDurum, misafirId, odaId, baslangic, bitis);
    }

    public async Task<RezervasyonDetayDto> GetByIdAsync(int id, string rol, int? misafirId)
    {
        var rezervasyon = await _rezervasyonRepository.GetByIdAsync(id)
            ?? throw new BusinessException("Rezervasyon bulunamadı.", StatusCodes.Status404NotFound);

        if (rol == "misafir" && rezervasyon.MisafirID != misafirId)
        {
            throw new BusinessException("Yalnızca kendi rezervasyonlarınızı görüntüleyebilirsiniz.", StatusCodes.Status403Forbidden);
        }

        return rezervasyon;
    }

    public Task<IEnumerable<RezervasyonDetayDto>> GetMyReservationsAsync(int misafirId)
    {
        return _rezervasyonRepository.GetAllAsync(misafirId: misafirId);
    }

    public Task<IEnumerable<GecmisKonaklamaDto>> GetMyPastStaysAsync(int misafirId)
    {
        return _rezervasyonRepository.GetGecmisKonaklamalarByMisafirIdAsync(misafirId);
    }

    public async Task<RezervasyonDetayDto> CreateAsync(
        RezervasyonCreateDto dto,
        int kullaniciId,
        string rol,
        int? tokenMisafirId)
    {
        int misafirId;
        if (rol == "misafir")
        {
            misafirId = tokenMisafirId
                ?? throw new BusinessException("Bu kullanıcıya bağlı misafir profili bulunamadı.", StatusCodes.Status403Forbidden);
        }
        else
        {
            misafirId = dto.MisafirID
                ?? throw new BusinessException("Resepsiyon/yönetici rezervasyon oluştururken MisafirID zorunludur.");
        }

        if (dto.CikisTarihi.Date <= dto.GirisTarihi.Date)
        {
            throw new BusinessException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }

        var oda = await _odaRepository.GetByIdAsync(dto.OdaID)
            ?? throw new BusinessException("Seçilen oda bulunamadı.", StatusCodes.Status404NotFound);

        if (string.Equals(oda.Durum, "bakimda", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("Bakımda olan odaya rezervasyon yapılamaz.");
        }

        // Tarih çakışması ve kapasite kontrolü veritabanı seviyesinde (sp_RezervasyonOlustur + trg_rez_cakisma_bi) yapılır.
        var created = await _rezervasyonRepository.OlusturAsync(
            misafirId,
            dto.OdaID,
            kullaniciId,
            dto.GirisTarihi,
            dto.CikisTarihi,
            dto.KisiSayisi);

        return await _rezervasyonRepository.GetByIdAsync(created.RezervasyonID)
            ?? throw new BusinessException("Oluşturulan rezervasyon okunamadı.", StatusCodes.Status500InternalServerError);
    }

    public async Task<RezervasyonOnaySonucDto> ConfirmAsync(int rezervasyonId, int kullaniciId)
    {
        await _rezervasyonRepository.OnaylaAsync(rezervasyonId, kullaniciId);

        var rezervasyon = await _rezervasyonRepository.GetByIdAsync(rezervasyonId)
            ?? throw new BusinessException("Rezervasyon bulunamadı.", StatusCodes.Status404NotFound);

        var (gonderildi, durumMesaji) = await _emailService.SendRezervasyonOnayEmailAsync(rezervasyon);

        return new RezervasyonOnaySonucDto
        {
            Rezervasyon = rezervasyon,
            EpostaGonderildi = gonderildi,
            EpostaDurumu = durumMesaji
        };
    }

    public async Task<RezervasyonDetayDto> CancelAsync(
        int rezervasyonId,
        int kullaniciId,
        string rol,
        int? tokenMisafirId)
    {
        var mevcut = await _rezervasyonRepository.GetByIdAsync(rezervasyonId)
            ?? throw new BusinessException("Rezervasyon bulunamadı.", StatusCodes.Status404NotFound);

        if (rol == "misafir" && mevcut.MisafirID != tokenMisafirId)
        {
            throw new BusinessException("Yalnızca kendi rezervasyonlarınızı iptal edebilirsiniz.", StatusCodes.Status403Forbidden);
        }

        await _rezervasyonRepository.IptalEtAsync(rezervasyonId, kullaniciId);

        return await _rezervasyonRepository.GetByIdAsync(rezervasyonId)
            ?? throw new BusinessException("Rezervasyon okunamadı.", StatusCodes.Status500InternalServerError);
    }
}
