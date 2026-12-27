using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarAPI.Data;
using RentACarAPI.DTOs;
using RentACarAPI.Helpers;
using RentACarAPI.Models;

namespace RentACarAPI.Controllers
{
    [Route("api/markalar")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly AppDataContext _db;
        private readonly ICacheService _cacheService;

        public BrandsController(AppDataContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _db.Markalar
                .Where(m => m.AktifMi)
                .Select(m => new MarkaGetDto
                {
                    Id = m.Id,
                    Ad = m.Ad,
                    Kategori = m.Kategori,
                    Ulke = m.Ulke,
                    AracSayisi = m.Araclar.Count(a => a.AktifMi)
                })
                .ToListAsync();

            return Ok(brands);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz marka ID.");

            var brand = await _db.Markalar
                .Where(m => m.Id == id && m.AktifMi)
                .Select(m => new MarkaGetDto
                {
                    Id = m.Id,
                    Ad = m.Ad,
                    Kategori = m.Kategori,
                    Ulke = m.Ulke,
                    AracSayisi = m.Araclar.Count(a => a.AktifMi)
                })
                .FirstOrDefaultAsync();

            if (brand == null)
                return NotFound("Marka bulunamadı.");

            return Ok(brand);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Insert(MarkaInsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Ad) || string.IsNullOrWhiteSpace(dto.Kategori))
                return BadRequest("Marka adı ve kategori alanları zorunludur.");

            var brand = new Marka
            {
                Ad = dto.Ad.Trim(),
                Kategori = dto.Kategori.Trim(),
                Ulke = dto.Ulke?.Trim(),
                AktifMi = true
            };

            await _db.Markalar.AddAsync(brand);
            await _db.SaveChangesAsync();

            var result = new MarkaGetDto
            {
                Id = brand.Id,
                Ad = brand.Ad,
                Kategori = brand.Kategori,
                Ulke = brand.Ulke,
                AracSayisi = 0
            };

            return CreatedAtAction(nameof(GetById), new { id = brand.Id }, result);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, MarkaUpdateDto dto)
        {
            if (id <= 0)
                return BadRequest("Geçersiz marka ID.");

            if (string.IsNullOrWhiteSpace(dto.Ad) || string.IsNullOrWhiteSpace(dto.Kategori))
                return BadRequest("Marka adı ve kategori alanları zorunludur.");

            var brand = await _db.Markalar
                .Include(m => m.Araclar)
                .FirstOrDefaultAsync(m => m.Id == id && m.AktifMi);

            if (brand == null)
                return NotFound("Marka bulunamadı.");

            brand.Ad = dto.Ad.Trim();
            brand.Kategori = dto.Kategori.Trim();
            brand.Ulke = dto.Ulke?.Trim();

            _db.Entry(brand).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return Ok(new MarkaGetDto
            {
                Id = brand.Id,
                Ad = brand.Ad,
                Kategori = brand.Kategori,
                Ulke = brand.Ulke,
                AracSayisi = brand.Araclar.Count(a => a.AktifMi)
            });
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz marka ID.");

            var brand = await _db.Markalar.FirstOrDefaultAsync(m => m.Id == id && m.AktifMi);
            if (brand == null)
                return NotFound("Marka bulunamadı.");

            brand.AktifMi = false;
            _db.Entry(brand).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return NoContent();
        }

        [Authorize]
        [HttpGet("silinenler")]
        public async Task<IActionResult> GetDeleted()
        {
            var deletedBrands = await _db.Markalar
                .Where(m => !m.AktifMi)
                .Select(m => new MarkaGetDto
                {
                    Id = m.Id,
                    Ad = m.Ad,
                    Kategori = m.Kategori,
                    Ulke = m.Ulke,
                    AracSayisi = m.Araclar.Count(a => a.AktifMi)
                })
                .ToListAsync();

            return Ok(deletedBrands);
        }

        [Authorize]
        [HttpPut("{id:int}/geri-yukle")]
        public async Task<IActionResult> Restore(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz marka ID.");

            var brand = await _db.Markalar
                .Include(m => m.Araclar)
                .FirstOrDefaultAsync(m => m.Id == id && !m.AktifMi);

            if (brand == null)
                return NotFound("Geri yüklenecek silinmiş marka bulunamadı.");

            brand.AktifMi = true;
            _db.Entry(brand).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            await _cacheService.RemoveAsync(RedisCacheService.AvailableVehiclesCacheKey);

            return Ok(new MarkaGetDto
            {
                Id = brand.Id,
                Ad = brand.Ad,
                Kategori = brand.Kategori,
                Ulke = brand.Ulke,
                AracSayisi = brand.Araclar.Count(a => a.AktifMi)
            });
        }
    }
}
