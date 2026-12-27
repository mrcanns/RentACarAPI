using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarAPI.Data;
using RentACarAPI.DTOs;
using RentACarAPI.Helpers;
using RentACarAPI.Models;

namespace RentACarAPI.Controllers
{
    [Route("api/araclar")]
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly AppDataContext _db;
        private readonly ICacheService _cacheService;

        public VehiclesController(AppDataContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var vehicles = await _db.Araclar
                .Where(a => a.AktifMi && a.Marka.AktifMi)
                .Select(a => new AracGetDto
                {
                    Id = a.Id,
                    ModelAdi = a.ModelAdi,
                    Plaka = a.Plaka,
                    ModelYili = a.ModelYili,
                    Renk = a.Renk,
                    YakitTipi = a.YakitTipi,
                    VitesTipi = a.VitesTipi,
                    GunlukUcret = a.GunlukUcret,
                    DepozitoUcreti = a.DepozitoUcreti,
                    Kilometre = a.Kilometre,
                    MusaitMi = a.MusaitMi,
                    MarkaId = a.MarkaId,
                    MarkaAdi = a.Marka.Ad,
                    MarkaKategori = a.Marka.Kategori
                })
                .ToListAsync();

            return Ok(vehicles);
        }

        [HttpGet("musait")]
        public async Task<IActionResult> GetAvailable()
        {
            var cachedVehicles = await _cacheService
                .GetAsync<List<AracGetDto>>(RedisCacheService.AvailableVehiclesCacheKey);

            if (cachedVehicles != null)
            {
                Response.Headers["X-Cache"] = "HIT";
                return Ok(cachedVehicles);
            }

            var availableVehicles = await _db.Araclar
                .Where(a => a.AktifMi && a.MusaitMi && a.Marka.AktifMi)
                .Select(a => new AracGetDto
                {
                    Id = a.Id,
                    ModelAdi = a.ModelAdi,
                    Plaka = a.Plaka,
                    ModelYili = a.ModelYili,
                    Renk = a.Renk,
                    YakitTipi = a.YakitTipi,
                    VitesTipi = a.VitesTipi,
                    GunlukUcret = a.GunlukUcret,
                    DepozitoUcreti = a.DepozitoUcreti,
                    Kilometre = a.Kilometre,
                    MusaitMi = a.MusaitMi,
                    MarkaId = a.MarkaId,
                    MarkaAdi = a.Marka.Ad,
                    MarkaKategori = a.Marka.Kategori
                })
                .ToListAsync();

            await _cacheService.SetAsync(
                RedisCacheService.AvailableVehiclesCacheKey,
                availableVehicles,
                TimeSpan.FromMinutes(5));

            Response.Headers["X-Cache"] = "MISS";
            return Ok(availableVehicles);
        }

        [HttpGet("markaya-gore/{markaId:int}")]
        public async Task<IActionResult> GetByBrandId(int markaId)
        {
            if (markaId <= 0)
                return BadRequest("Geçersiz marka ID.");

            var vehicles = await _db.Araclar
                .Where(a => a.MarkaId == markaId && a.AktifMi && a.Marka.AktifMi)
                .Select(a => new AracGetDto
                {
                    Id = a.Id,
                    ModelAdi = a.ModelAdi,
                    Plaka = a.Plaka,
                    ModelYili = a.ModelYili,
                    Renk = a.Renk,
                    YakitTipi = a.YakitTipi,
                    VitesTipi = a.VitesTipi,
                    GunlukUcret = a.GunlukUcret,
                    DepozitoUcreti = a.DepozitoUcreti,
                    Kilometre = a.Kilometre,
                    MusaitMi = a.MusaitMi,
                    MarkaId = a.MarkaId,
                    MarkaAdi = a.Marka.Ad,
                    MarkaKategori = a.Marka.Kategori
                })
                .ToListAsync();

            return Ok(vehicles);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz araç ID.");

            var vehicle = await _db.Araclar
                .Include(a => a.Marka)
                .FirstOrDefaultAsync(a => a.Id == id && a.AktifMi && a.Marka.AktifMi);

            if (vehicle == null)
                return NotFound("Araç bulunamadı.");

            return Ok(MapToGetDto(vehicle));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Insert(AracInsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ModelAdi) || string.IsNullOrWhiteSpace(dto.Plaka))
                return BadRequest("Model adı ve plaka alanları zorunludur.");

            var brand = await _db.Markalar.FirstOrDefaultAsync(m => m.Id == dto.MarkaId && m.AktifMi);
            if (brand == null)
                return BadRequest("Belirtilen marka bulunamadı veya pasif durumda.");

            string normalizedPlate = dto.Plaka.Trim().ToUpperInvariant();
            bool plateExists = await _db.Araclar.AnyAsync(a => a.Plaka == normalizedPlate);
            if (plateExists)
                return BadRequest("Bu plaka numarasına sahip bir araç zaten kayıtlı.");

            var vehicle = new Arac
            {
                ModelAdi = dto.ModelAdi.Trim(),
                Plaka = normalizedPlate,
                ModelYili = dto.ModelYili,
                Renk = dto.Renk.Trim(),
                YakitTipi = dto.YakitTipi.Trim(),
                VitesTipi = dto.VitesTipi.Trim(),
                GunlukUcret = dto.GunlukUcret,
                DepozitoUcreti = dto.DepozitoUcreti,
                Kilometre = dto.Kilometre,
                MusaitMi = true,
                AktifMi = true,
                MarkaId = brand.Id,
                Marka = brand
            };

            await _db.Araclar.AddAsync(vehicle);
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, MapToGetDto(vehicle));
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, AracUpdateDto dto)
        {
            if (id <= 0)
                return BadRequest("Geçersiz araç ID.");

            var vehicle = await _db.Araclar
                .Include(a => a.Marka)
                .FirstOrDefaultAsync(a => a.Id == id && a.AktifMi);

            if (vehicle == null)
                return NotFound("Araç bulunamadı.");

            var brand = await _db.Markalar.FirstOrDefaultAsync(m => m.Id == dto.MarkaId && m.AktifMi);
            if (brand == null)
                return BadRequest("Belirtilen marka bulunamadı veya pasif durumda.");

            string normalizedPlate = dto.Plaka.Trim().ToUpperInvariant();
            bool plateInUse = await _db.Araclar.AnyAsync(a => a.Plaka == normalizedPlate && a.Id != id);
            if (plateInUse)
                return BadRequest("Bu plaka numarası başka bir araca kayıtlı.");

            vehicle.ModelAdi = dto.ModelAdi.Trim();
            vehicle.Plaka = normalizedPlate;
            vehicle.ModelYili = dto.ModelYili;
            vehicle.Renk = dto.Renk.Trim();
            vehicle.YakitTipi = dto.YakitTipi.Trim();
            vehicle.VitesTipi = dto.VitesTipi.Trim();
            vehicle.GunlukUcret = dto.GunlukUcret;
            vehicle.DepozitoUcreti = dto.DepozitoUcreti;
            vehicle.Kilometre = dto.Kilometre;
            vehicle.MusaitMi = dto.MusaitMi;
            vehicle.MarkaId = brand.Id;
            vehicle.Marka = brand;

            _db.Entry(vehicle).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return Ok(MapToGetDto(vehicle));
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz araç ID.");

            var vehicle = await _db.Araclar.FirstOrDefaultAsync(a => a.Id == id && a.AktifMi);
            if (vehicle == null)
                return NotFound("Araç bulunamadı.");

            vehicle.AktifMi = false;
            vehicle.MusaitMi = false;

            _db.Entry(vehicle).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return NoContent();
        }

        [Authorize]
        [HttpGet("silinenler")]
        public async Task<IActionResult> GetDeleted()
        {
            var deletedVehicles = await _db.Araclar
                .Where(a => !a.AktifMi)
                .Select(a => new AracGetDto
                {
                    Id = a.Id,
                    ModelAdi = a.ModelAdi,
                    Plaka = a.Plaka,
                    ModelYili = a.ModelYili,
                    Renk = a.Renk,
                    YakitTipi = a.YakitTipi,
                    VitesTipi = a.VitesTipi,
                    GunlukUcret = a.GunlukUcret,
                    DepozitoUcreti = a.DepozitoUcreti,
                    Kilometre = a.Kilometre,
                    MusaitMi = a.MusaitMi,
                    MarkaId = a.MarkaId,
                    MarkaAdi = a.Marka.Ad,
                    MarkaKategori = a.Marka.Kategori
                })
                .ToListAsync();

            return Ok(deletedVehicles);
        }

        [Authorize]
        [HttpPut("{id:int}/geri-yukle")]
        public async Task<IActionResult> Restore(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz araç ID.");

            var vehicle = await _db.Araclar
                .Include(a => a.Marka)
                .FirstOrDefaultAsync(a => a.Id == id && !a.AktifMi);

            if (vehicle == null)
                return NotFound("Geri yüklenecek silinmiş araç bulunamadı.");

            if (!vehicle.Marka.AktifMi)
                return BadRequest("Aracın bağlı olduğu marka silinmiş durumda. Önce markayı geri yükleyin.");

            bool hasActiveRental = await _db.Kiralamalar
                .AnyAsync(k => k.AracId == vehicle.Id && k.AktifMi && k.Durum == "Aktif");

            vehicle.AktifMi = true;
            vehicle.MusaitMi = !hasActiveRental;

            _db.Entry(vehicle).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return Ok(MapToGetDto(vehicle));
        }

        [Authorize]
        [HttpPut("{id:int}/kirala")]
        public async Task<IActionResult> RentVehicle(int id, AracKiralaDto dto)
        {
            if (id <= 0)
                return BadRequest("Geçersiz araç ID.");

            var vehicle = await _db.Araclar
                .Include(a => a.Marka)
                .FirstOrDefaultAsync(a => a.Id == id && a.AktifMi && a.Marka.AktifMi);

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

            return Ok(new KiralamaGetDto
            {
                Id = rental.Id,
                AracId = vehicle.Id,
                AracPlaka = vehicle.Plaka,
                AracModel = vehicle.ModelAdi,
                MarkaAdi = vehicle.Marka.Ad,
                MusteriId = customer.Id,
                MusteriAdSoyad = $"{customer.Ad} {customer.Soyad}",
                MusteriTcKimlikNo = customer.TcKimlikNo,
                MusteriEhliyetNo = customer.EhliyetNo,
                BaslangicTarihi = rental.BaslangicTarihi,
                BitisTarihi = rental.BitisTarihi,
                TeslimTarihi = rental.TeslimTarihi,
                BaslangicKm = rental.BaslangicKm,
                EklenenKm = rental.EklenenKm,
                BitisKm = rental.BitisKm,
                GunSayisi = rental.GunSayisi,
                GunlukUcret = rental.GunlukUcret,
                ToplamUcret = rental.ToplamUcret,
                DepozitoTutari = rental.DepozitoTutari,
                DepozitoAlindiMi = rental.DepozitoAlindiMi,
                Durum = rental.Durum,
                Notlar = rental.Notlar
            });
        }

        [Authorize]
        [HttpPut("{id:int}/teslim-al")]
        public async Task<IActionResult> ReturnVehicle(int id, [FromBody] AracTeslimDto? dto = null)
        {
            if (id <= 0)
                return BadRequest("Geçersiz araç ID.");

            var vehicle = await _db.Araclar
                .Include(a => a.Marka)
                .FirstOrDefaultAsync(a => a.Id == id && a.AktifMi && a.Marka.AktifMi);

            if (vehicle == null)
                return NotFound("Araç bulunamadı.");

            if (vehicle.MusaitMi)
                return BadRequest("Bu araç zaten müsait durumda.");

            int extraKm = dto?.EkstraKm ?? 0;
            vehicle.Kilometre += extraKm;
            vehicle.MusaitMi = true;
            _db.Entry(vehicle).State = EntityState.Modified;

            var activeRental = await _db.Kiralamalar
                .Where(k => k.AracId == vehicle.Id && k.AktifMi && k.Durum == "Aktif")
                .OrderByDescending(k => k.Id)
                .FirstOrDefaultAsync();

            if (activeRental != null)
            {
                activeRental.EklenenKm += extraKm;
                activeRental.BitisKm = vehicle.Kilometre;
                activeRental.TeslimTarihi = DateOnly.FromDateTime(DateTime.Today);
                activeRental.Durum = "Tamamlandi";
                if (!string.IsNullOrWhiteSpace(dto?.TeslimNotu))
                    activeRental.Notlar = string.IsNullOrWhiteSpace(activeRental.Notlar)
                        ? dto.TeslimNotu.Trim()
                        : $"{activeRental.Notlar} | Teslim: {dto.TeslimNotu.Trim()}";

                _db.Entry(activeRental).State = EntityState.Modified;
            }

            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return Ok(MapToGetDto(vehicle));
        }

        private static AracGetDto MapToGetDto(Arac a)
        {
            return new AracGetDto
            {
                Id = a.Id,
                ModelAdi = a.ModelAdi,
                Plaka = a.Plaka,
                ModelYili = a.ModelYili,
                Renk = a.Renk,
                YakitTipi = a.YakitTipi,
                VitesTipi = a.VitesTipi,
                GunlukUcret = a.GunlukUcret,
                DepozitoUcreti = a.DepozitoUcreti,
                Kilometre = a.Kilometre,
                MusaitMi = a.MusaitMi,
                MarkaId = a.MarkaId,
                MarkaAdi = a.Marka?.Ad ?? string.Empty,
                MarkaKategori = a.Marka?.Kategori ?? string.Empty
            };
        }
    }
}
