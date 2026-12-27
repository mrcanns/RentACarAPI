using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarAPI.Data;
using RentACarAPI.DTOs;
using RentACarAPI.Helpers;
using RentACarAPI.Models;

namespace RentACarAPI.Controllers
{
    [Route("api/kiralamalar")]
    [ApiController]
    [Authorize]
    public class RentalsController : ControllerBase
    {
        private readonly AppDataContext _db;
        private readonly ICacheService _cacheService;

        public RentalsController(AppDataContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rentals = await _db.Kiralamalar
                .Where(k => k.AktifMi)
                .OrderByDescending(k => k.Id)
                .Select(k => new KiralamaGetDto
                {
                    Id = k.Id,
                    AracId = k.AracId,
                    AracPlaka = k.Arac.Plaka,
                    AracModel = k.Arac.ModelAdi,
                    MarkaAdi = k.Arac.Marka.Ad,
                    MusteriId = k.MusteriId,
                    MusteriAdSoyad = k.Musteri.Ad + " " + k.Musteri.Soyad,
                    MusteriTcKimlikNo = k.Musteri.TcKimlikNo,
                    MusteriEhliyetNo = k.Musteri.EhliyetNo,
                    BaslangicTarihi = k.BaslangicTarihi,
                    BitisTarihi = k.BitisTarihi,
                    TeslimTarihi = k.TeslimTarihi,
                    BaslangicKm = k.BaslangicKm,
                    EklenenKm = k.EklenenKm,
                    BitisKm = k.BitisKm,
                    GunSayisi = k.GunSayisi,
                    GunlukUcret = k.GunlukUcret,
                    ToplamUcret = k.ToplamUcret,
                    DepozitoTutari = k.DepozitoTutari,
                    DepozitoAlindiMi = k.DepozitoAlindiMi,
                    Durum = k.Durum,
                    Notlar = k.Notlar
                })
                .ToListAsync();

            return Ok(rentals);
        }

        [HttpGet("aktif")]
        public async Task<IActionResult> GetActive()
        {
            var rentals = await _db.Kiralamalar
                .Where(k => k.AktifMi && k.Durum == "Aktif")
                .OrderByDescending(k => k.Id)
                .Select(k => new KiralamaGetDto
                {
                    Id = k.Id,
                    AracId = k.AracId,
                    AracPlaka = k.Arac.Plaka,
                    AracModel = k.Arac.ModelAdi,
                    MarkaAdi = k.Arac.Marka.Ad,
                    MusteriId = k.MusteriId,
                    MusteriAdSoyad = k.Musteri.Ad + " " + k.Musteri.Soyad,
                    MusteriTcKimlikNo = k.Musteri.TcKimlikNo,
                    MusteriEhliyetNo = k.Musteri.EhliyetNo,
                    BaslangicTarihi = k.BaslangicTarihi,
                    BitisTarihi = k.BitisTarihi,
                    TeslimTarihi = k.TeslimTarihi,
                    BaslangicKm = k.BaslangicKm,
                    EklenenKm = k.EklenenKm,
                    BitisKm = k.BitisKm,
                    GunSayisi = k.GunSayisi,
                    GunlukUcret = k.GunlukUcret,
                    ToplamUcret = k.ToplamUcret,
                    DepozitoTutari = k.DepozitoTutari,
                    DepozitoAlindiMi = k.DepozitoAlindiMi,
                    Durum = k.Durum,
                    Notlar = k.Notlar
                })
                .ToListAsync();

            return Ok(rentals);
        }

        [HttpGet("musteri/{musteriId:int}")]
        public async Task<IActionResult> GetByCustomerId(int musteriId)
        {
            if (musteriId <= 0)
                return BadRequest("Geçersiz müşteri ID.");

            var rentals = await _db.Kiralamalar
                .Where(k => k.AktifMi && k.MusteriId == musteriId)
                .OrderByDescending(k => k.Id)
                .Select(k => new KiralamaGetDto
                {
                    Id = k.Id,
                    AracId = k.AracId,
                    AracPlaka = k.Arac.Plaka,
                    AracModel = k.Arac.ModelAdi,
                    MarkaAdi = k.Arac.Marka.Ad,
                    MusteriId = k.MusteriId,
                    MusteriAdSoyad = k.Musteri.Ad + " " + k.Musteri.Soyad,
                    MusteriTcKimlikNo = k.Musteri.TcKimlikNo,
                    MusteriEhliyetNo = k.Musteri.EhliyetNo,
                    BaslangicTarihi = k.BaslangicTarihi,
                    BitisTarihi = k.BitisTarihi,
                    TeslimTarihi = k.TeslimTarihi,
                    BaslangicKm = k.BaslangicKm,
                    EklenenKm = k.EklenenKm,
                    BitisKm = k.BitisKm,
                    GunSayisi = k.GunSayisi,
                    GunlukUcret = k.GunlukUcret,
                    ToplamUcret = k.ToplamUcret,
                    DepozitoTutari = k.DepozitoTutari,
                    DepozitoAlindiMi = k.DepozitoAlindiMi,
                    Durum = k.Durum,
                    Notlar = k.Notlar
                })
                .ToListAsync();

            return Ok(rentals);
        }

        [HttpGet("arac/{aracId:int}")]
        public async Task<IActionResult> GetByVehicleId(int aracId)
        {
            if (aracId <= 0)
                return BadRequest("Geçersiz araç ID.");

            var rentals = await _db.Kiralamalar
                .Where(k => k.AktifMi && k.AracId == aracId)
                .OrderByDescending(k => k.Id)
                .Select(k => new KiralamaGetDto
                {
                    Id = k.Id,
                    AracId = k.AracId,
                    AracPlaka = k.Arac.Plaka,
                    AracModel = k.Arac.ModelAdi,
                    MarkaAdi = k.Arac.Marka.Ad,
                    MusteriId = k.MusteriId,
                    MusteriAdSoyad = k.Musteri.Ad + " " + k.Musteri.Soyad,
                    MusteriTcKimlikNo = k.Musteri.TcKimlikNo,
                    MusteriEhliyetNo = k.Musteri.EhliyetNo,
                    BaslangicTarihi = k.BaslangicTarihi,
                    BitisTarihi = k.BitisTarihi,
                    TeslimTarihi = k.TeslimTarihi,
                    BaslangicKm = k.BaslangicKm,
                    EklenenKm = k.EklenenKm,
                    BitisKm = k.BitisKm,
                    GunSayisi = k.GunSayisi,
                    GunlukUcret = k.GunlukUcret,
                    ToplamUcret = k.ToplamUcret,
                    DepozitoTutari = k.DepozitoTutari,
                    DepozitoAlindiMi = k.DepozitoAlindiMi,
                    Durum = k.Durum,
                    Notlar = k.Notlar
                })
                .ToListAsync();

            return Ok(rentals);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kiralama ID.");

            var rental = await _db.Kiralamalar
                .Where(k => k.Id == id && k.AktifMi)
                .Select(k => new KiralamaGetDto
                {
                    Id = k.Id,
                    AracId = k.AracId,
                    AracPlaka = k.Arac.Plaka,
                    AracModel = k.Arac.ModelAdi,
                    MarkaAdi = k.Arac.Marka.Ad,
                    MusteriId = k.MusteriId,
                    MusteriAdSoyad = k.Musteri.Ad + " " + k.Musteri.Soyad,
                    MusteriTcKimlikNo = k.Musteri.TcKimlikNo,
                    MusteriEhliyetNo = k.Musteri.EhliyetNo,
                    BaslangicTarihi = k.BaslangicTarihi,
                    BitisTarihi = k.BitisTarihi,
                    TeslimTarihi = k.TeslimTarihi,
                    BaslangicKm = k.BaslangicKm,
                    EklenenKm = k.EklenenKm,
                    BitisKm = k.BitisKm,
                    GunSayisi = k.GunSayisi,
                    GunlukUcret = k.GunlukUcret,
                    ToplamUcret = k.ToplamUcret,
                    DepozitoTutari = k.DepozitoTutari,
                    DepozitoAlindiMi = k.DepozitoAlindiMi,
                    Durum = k.Durum,
                    Notlar = k.Notlar
                })
                .FirstOrDefaultAsync();

            if (rental == null)
                return NotFound("Kiralama kaydı bulunamadı.");

            return Ok(rental);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(KiralamaInsertDto dto)
        {
            var vehicle = await _db.Araclar
                .Include(a => a.Marka)
                .FirstOrDefaultAsync(a => a.Id == dto.AracId && a.AktifMi && a.Marka.AktifMi);

            if (vehicle == null)
                return NotFound("Araç bulunamadı.");

            if (!vehicle.MusaitMi)
                return BadRequest("Bu araç şu anda müsait değil (zaten kirada).");

            var customer = await _db.Musteriler
                .FirstOrDefaultAsync(m => m.Id == dto.MusteriId && m.AktifMi);

            if (customer == null)
                return BadRequest("Müşteri bulunamadı. Kiralama için kimlik ve ehliyet bilgileri kayıtlı müşteri gereklidir.");

            if (string.IsNullOrWhiteSpace(customer.TcKimlikNo) || string.IsNullOrWhiteSpace(customer.EhliyetNo))
                return BadRequest("Müşterinin TC Kimlik No veya Ehliyet No bilgisi eksik.");

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (customer.DogumTarihi > today.AddYears(-18))
                return BadRequest("Araç kiralayabilmek için müşteri en az 18 yaşında olmalıdır.");

            if (dto.BitisTarihi < dto.BaslangicTarihi)
                return BadRequest("Bitiş tarihi başlangıç tarihinden önce olamaz.");

            if (vehicle.DepozitoUcreti > 0 && !dto.DepozitoAlindiMi)
                return BadRequest("Bu araç için depozito alınmadan kiralama yapılamaz.");

            int days = Math.Max(1, dto.BitisTarihi.DayNumber - dto.BaslangicTarihi.DayNumber);
            int startKm = vehicle.Kilometre;

            vehicle.MusaitMi = false;
            vehicle.Kilometre += dto.EklenenKm;

            var rental = new Kiralama
            {
                AracId = vehicle.Id,
                Arac = vehicle,
                MusteriId = customer.Id,
                Musteri = customer,
                BaslangicTarihi = dto.BaslangicTarihi,
                BitisTarihi = dto.BitisTarihi,
                BaslangicKm = startKm,
                EklenenKm = dto.EklenenKm,
                BitisKm = vehicle.Kilometre,
                GunSayisi = days,
                GunlukUcret = vehicle.GunlukUcret,
                ToplamUcret = days * vehicle.GunlukUcret,
                DepozitoTutari = vehicle.DepozitoUcreti,
                DepozitoAlindiMi = dto.DepozitoAlindiMi,
                Durum = "Aktif",
                Notlar = dto.Notlar?.Trim(),
                AktifMi = true
            };

            _db.Entry(vehicle).State = EntityState.Modified;
            await _db.Kiralamalar.AddAsync(rental);
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return CreatedAtAction(nameof(GetById), new { id = rental.Id }, MapToGetDto(rental));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, KiralamaUpdateDto dto)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kiralama ID.");

            var rental = await _db.Kiralamalar
                .Include(k => k.Arac)
                    .ThenInclude(a => a.Marka)
                .Include(k => k.Musteri)
                .FirstOrDefaultAsync(k => k.Id == id && k.AktifMi);

            if (rental == null)
                return NotFound("Kiralama kaydı bulunamadı.");

            if (rental.Durum != "Aktif")
                return BadRequest("Yalnızca aktif kiralama kayıtları güncellenebilir.");

            if (dto.BitisTarihi < rental.BaslangicTarihi)
                return BadRequest("Bitiş tarihi başlangıç tarihinden önce olamaz.");

            int days = Math.Max(1, dto.BitisTarihi.DayNumber - rental.BaslangicTarihi.DayNumber);

            rental.BitisTarihi = dto.BitisTarihi;
            rental.GunSayisi = days;
            rental.ToplamUcret = days * rental.GunlukUcret;
            rental.DepozitoAlindiMi = dto.DepozitoAlindiMi;
            rental.Notlar = dto.Notlar?.Trim();

            _db.Entry(rental).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(MapToGetDto(rental));
        }

        [HttpPut("{id:int}/teslim-al")]
        public async Task<IActionResult> ReturnRental(int id, [FromBody] AracTeslimDto? dto = null)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kiralama ID.");

            var rental = await _db.Kiralamalar
                .Include(k => k.Arac)
                    .ThenInclude(a => a.Marka)
                .Include(k => k.Musteri)
                .FirstOrDefaultAsync(k => k.Id == id && k.AktifMi);

            if (rental == null)
                return NotFound("Kiralama kaydı bulunamadı.");

            if (rental.Durum != "Aktif")
                return BadRequest("Bu kiralama zaten sonlandırılmış.");

            int extraKm = dto?.EkstraKm ?? 0;

            rental.Arac.Kilometre += extraKm;
            rental.Arac.MusaitMi = true;
            rental.EklenenKm += extraKm;
            rental.BitisKm = rental.Arac.Kilometre;
            rental.TeslimTarihi = DateOnly.FromDateTime(DateTime.Today);
            rental.Durum = "Tamamlandi";

            if (!string.IsNullOrWhiteSpace(dto?.TeslimNotu))
                rental.Notlar = string.IsNullOrWhiteSpace(rental.Notlar)
                    ? dto.TeslimNotu.Trim()
                    : $"{rental.Notlar} | Teslim: {dto.TeslimNotu.Trim()}";

            _db.Entry(rental.Arac).State = EntityState.Modified;
            _db.Entry(rental).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return Ok(MapToGetDto(rental));
        }

        [HttpPut("{id:int}/iptal")]
        public async Task<IActionResult> CancelRental(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kiralama ID.");

            var rental = await _db.Kiralamalar
                .Include(k => k.Arac)
                    .ThenInclude(a => a.Marka)
                .Include(k => k.Musteri)
                .FirstOrDefaultAsync(k => k.Id == id && k.AktifMi);

            if (rental == null)
                return NotFound("Kiralama kaydı bulunamadı.");

            if (rental.Durum != "Aktif")
                return BadRequest("Yalnızca aktif kiralama kayıtları iptal edilebilir.");

            rental.Durum = "IptalEdildi";
            rental.Arac.MusaitMi = true;

            _db.Entry(rental.Arac).State = EntityState.Modified;
            _db.Entry(rental).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return Ok(MapToGetDto(rental));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kiralama ID.");

            var rental = await _db.Kiralamalar
                .Include(k => k.Arac)
                .FirstOrDefaultAsync(k => k.Id == id && k.AktifMi);

            if (rental == null)
                return NotFound("Kiralama kaydı bulunamadı.");

            if (rental.Durum == "Aktif")
            {
                rental.Durum = "IptalEdildi";
                rental.Arac.MusaitMi = true;
                _db.Entry(rental.Arac).State = EntityState.Modified;
            }

            rental.AktifMi = false;
            _db.Entry(rental).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return NoContent();
        }

        [HttpGet("silinenler")]
        public async Task<IActionResult> GetDeleted()
        {
            var deletedRentals = await _db.Kiralamalar
                .Where(k => !k.AktifMi)
                .OrderByDescending(k => k.Id)
                .Select(k => new KiralamaGetDto
                {
                    Id = k.Id,
                    AracId = k.AracId,
                    AracPlaka = k.Arac.Plaka,
                    AracModel = k.Arac.ModelAdi,
                    MarkaAdi = k.Arac.Marka.Ad,
                    MusteriId = k.MusteriId,
                    MusteriAdSoyad = k.Musteri.Ad + " " + k.Musteri.Soyad,
                    MusteriTcKimlikNo = k.Musteri.TcKimlikNo,
                    MusteriEhliyetNo = k.Musteri.EhliyetNo,
                    BaslangicTarihi = k.BaslangicTarihi,
                    BitisTarihi = k.BitisTarihi,
                    TeslimTarihi = k.TeslimTarihi,
                    BaslangicKm = k.BaslangicKm,
                    EklenenKm = k.EklenenKm,
                    BitisKm = k.BitisKm,
                    GunSayisi = k.GunSayisi,
                    GunlukUcret = k.GunlukUcret,
                    ToplamUcret = k.ToplamUcret,
                    DepozitoTutari = k.DepozitoTutari,
                    DepozitoAlindiMi = k.DepozitoAlindiMi,
                    Durum = k.Durum,
                    Notlar = k.Notlar
                })
                .ToListAsync();

            return Ok(deletedRentals);
        }

        [HttpPut("{id:int}/geri-yukle")]
        public async Task<IActionResult> Restore(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kiralama ID.");

            var rental = await _db.Kiralamalar
                .Include(k => k.Arac)
                    .ThenInclude(a => a.Marka)
                .Include(k => k.Musteri)
                .FirstOrDefaultAsync(k => k.Id == id && !k.AktifMi);

            if (rental == null)
                return NotFound("Geri yüklenecek silinmiş kiralama kaydı bulunamadı.");

            rental.AktifMi = true;
            _db.Entry(rental).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(MapToGetDto(rental));
        }

        private static KiralamaGetDto MapToGetDto(Kiralama k)
        {
            return new KiralamaGetDto
            {
                Id = k.Id,
                AracId = k.AracId,
                AracPlaka = k.Arac?.Plaka ?? string.Empty,
                AracModel = k.Arac?.ModelAdi ?? string.Empty,
                MarkaAdi = k.Arac?.Marka?.Ad ?? string.Empty,
                MusteriId = k.MusteriId,
                MusteriAdSoyad = k.Musteri != null ? $"{k.Musteri.Ad} {k.Musteri.Soyad}" : string.Empty,
                MusteriTcKimlikNo = k.Musteri?.TcKimlikNo ?? string.Empty,
                MusteriEhliyetNo = k.Musteri?.EhliyetNo ?? string.Empty,
                BaslangicTarihi = k.BaslangicTarihi,
                BitisTarihi = k.BitisTarihi,
                TeslimTarihi = k.TeslimTarihi,
                BaslangicKm = k.BaslangicKm,
                EklenenKm = k.EklenenKm,
                BitisKm = k.BitisKm,
                GunSayisi = k.GunSayisi,
                GunlukUcret = k.GunlukUcret,
                ToplamUcret = k.ToplamUcret,
                DepozitoTutari = k.DepozitoTutari,
                DepozitoAlindiMi = k.DepozitoAlindiMi,
                Durum = k.Durum,
                Notlar = k.Notlar
            };
        }
    }
}
