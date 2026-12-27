using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarAPI.Data;
using RentACarAPI.DTOs;
using RentACarAPI.Models;

namespace RentACarAPI.Controllers
{
    [Route("api/musteriler")]
    [ApiController]
    [Authorize]
    public class CustomersController : ControllerBase
    {
        private readonly AppDataContext _db;

        public CustomersController(AppDataContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _db.Musteriler
                .Where(m => m.AktifMi)
                .Select(m => new MusteriGetDto
                {
                    Id = m.Id,
                    TcKimlikNo = m.TcKimlikNo,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Telefon = m.Telefon,
                    Eposta = m.Eposta,
                    Adres = m.Adres,
                    DogumTarihi = m.DogumTarihi,
                    EhliyetNo = m.EhliyetNo,
                    EhliyetSinifi = m.EhliyetSinifi,
                    EhliyetAlisTarihi = m.EhliyetAlisTarihi,
                    ToplamKiralamaSayisi = m.Kiralamalar.Count(k => k.AktifMi)
                })
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz müşteri ID.");

            var customer = await _db.Musteriler
                .Where(m => m.Id == id && m.AktifMi)
                .Select(m => new MusteriGetDto
                {
                    Id = m.Id,
                    TcKimlikNo = m.TcKimlikNo,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Telefon = m.Telefon,
                    Eposta = m.Eposta,
                    Adres = m.Adres,
                    DogumTarihi = m.DogumTarihi,
                    EhliyetNo = m.EhliyetNo,
                    EhliyetSinifi = m.EhliyetSinifi,
                    EhliyetAlisTarihi = m.EhliyetAlisTarihi,
                    ToplamKiralamaSayisi = m.Kiralamalar.Count(k => k.AktifMi)
                })
                .FirstOrDefaultAsync();

            if (customer == null)
                return NotFound("Müşteri bulunamadı.");

            return Ok(customer);
        }

        [HttpGet("tc/{tcKimlikNo}")]
        public async Task<IActionResult> GetByTcNo(string tcKimlikNo)
        {
            string normalizedTc = tcKimlikNo.Trim();

            var customer = await _db.Musteriler
                .Where(m => m.TcKimlikNo == normalizedTc && m.AktifMi)
                .Select(m => new MusteriGetDto
                {
                    Id = m.Id,
                    TcKimlikNo = m.TcKimlikNo,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Telefon = m.Telefon,
                    Eposta = m.Eposta,
                    Adres = m.Adres,
                    DogumTarihi = m.DogumTarihi,
                    EhliyetNo = m.EhliyetNo,
                    EhliyetSinifi = m.EhliyetSinifi,
                    EhliyetAlisTarihi = m.EhliyetAlisTarihi,
                    ToplamKiralamaSayisi = m.Kiralamalar.Count(k => k.AktifMi)
                })
                .FirstOrDefaultAsync();

            if (customer == null)
                return NotFound("Bu TC Kimlik No ile kayıtlı müşteri bulunamadı.");

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(MusteriInsertDto dto)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (dto.DogumTarihi > today.AddYears(-18))
                return BadRequest("Müşteri en az 18 yaşında olmalıdır.");

            if (dto.EhliyetAlisTarihi > today || dto.EhliyetAlisTarihi < dto.DogumTarihi.AddYears(16))
                return BadRequest("Geçersiz ehliyet alış tarihi.");

            string normalizedTc = dto.TcKimlikNo.Trim();
            string normalizedLicense = dto.EhliyetNo.Trim().ToUpperInvariant();

            if (await _db.Musteriler.AnyAsync(m => m.TcKimlikNo == normalizedTc))
                return BadRequest("Bu TC Kimlik No ile kayıtlı müşteri zaten mevcut.");

            if (await _db.Musteriler.AnyAsync(m => m.EhliyetNo == normalizedLicense))
                return BadRequest("Bu ehliyet numarası ile kayıtlı müşteri zaten mevcut.");

            var customer = new Musteri
            {
                TcKimlikNo = normalizedTc,
                Ad = dto.Ad.Trim(),
                Soyad = dto.Soyad.Trim(),
                Telefon = dto.Telefon.Trim(),
                Eposta = dto.Eposta.Trim().ToLowerInvariant(),
                Adres = dto.Adres.Trim(),
                DogumTarihi = dto.DogumTarihi,
                EhliyetNo = normalizedLicense,
                EhliyetSinifi = dto.EhliyetSinifi.Trim().ToUpperInvariant(),
                EhliyetAlisTarihi = dto.EhliyetAlisTarihi,
                AktifMi = true
            };

            await _db.Musteriler.AddAsync(customer);
            await _db.SaveChangesAsync();

            var result = new MusteriGetDto
            {
                Id = customer.Id,
                TcKimlikNo = customer.TcKimlikNo,
                Ad = customer.Ad,
                Soyad = customer.Soyad,
                Telefon = customer.Telefon,
                Eposta = customer.Eposta,
                Adres = customer.Adres,
                DogumTarihi = customer.DogumTarihi,
                EhliyetNo = customer.EhliyetNo,
                EhliyetSinifi = customer.EhliyetSinifi,
                EhliyetAlisTarihi = customer.EhliyetAlisTarihi,
                ToplamKiralamaSayisi = 0
            };

            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, MusteriUpdateDto dto)
        {
            if (id <= 0)
                return BadRequest("Geçersiz müşteri ID.");

            var customer = await _db.Musteriler
                .Include(m => m.Kiralamalar)
                .FirstOrDefaultAsync(m => m.Id == id && m.AktifMi);

            if (customer == null)
                return NotFound("Müşteri bulunamadı.");

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (dto.DogumTarihi > today.AddYears(-18))
                return BadRequest("Müşteri en az 18 yaşında olmalıdır.");

            if (dto.EhliyetAlisTarihi > today || dto.EhliyetAlisTarihi < dto.DogumTarihi.AddYears(16))
                return BadRequest("Geçersiz ehliyet alış tarihi.");

            string normalizedTc = dto.TcKimlikNo.Trim();
            string normalizedLicense = dto.EhliyetNo.Trim().ToUpperInvariant();

            if (await _db.Musteriler.AnyAsync(m => m.TcKimlikNo == normalizedTc && m.Id != id))
                return BadRequest("Bu TC Kimlik No başka bir müşteriye ait.");

            if (await _db.Musteriler.AnyAsync(m => m.EhliyetNo == normalizedLicense && m.Id != id))
                return BadRequest("Bu ehliyet numarası başka bir müşteriye ait.");

            customer.TcKimlikNo = normalizedTc;
            customer.Ad = dto.Ad.Trim();
            customer.Soyad = dto.Soyad.Trim();
            customer.Telefon = dto.Telefon.Trim();
            customer.Eposta = dto.Eposta.Trim().ToLowerInvariant();
            customer.Adres = dto.Adres.Trim();
            customer.DogumTarihi = dto.DogumTarihi;
            customer.EhliyetNo = normalizedLicense;
            customer.EhliyetSinifi = dto.EhliyetSinifi.Trim().ToUpperInvariant();
            customer.EhliyetAlisTarihi = dto.EhliyetAlisTarihi;

            _db.Entry(customer).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(new MusteriGetDto
            {
                Id = customer.Id,
                TcKimlikNo = customer.TcKimlikNo,
                Ad = customer.Ad,
                Soyad = customer.Soyad,
                Telefon = customer.Telefon,
                Eposta = customer.Eposta,
                Adres = customer.Adres,
                DogumTarihi = customer.DogumTarihi,
                EhliyetNo = customer.EhliyetNo,
                EhliyetSinifi = customer.EhliyetSinifi,
                EhliyetAlisTarihi = customer.EhliyetAlisTarihi,
                ToplamKiralamaSayisi = customer.Kiralamalar.Count(k => k.AktifMi)
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz müşteri ID.");

            var customer = await _db.Musteriler.FirstOrDefaultAsync(m => m.Id == id && m.AktifMi);
            if (customer == null)
                return NotFound("Müşteri bulunamadı.");

            bool hasActiveRental = await _db.Kiralamalar
                .AnyAsync(k => k.MusteriId == id && k.AktifMi && k.Durum == "Aktif");

            if (hasActiveRental)
                return BadRequest("Aktif kiralaması devam eden müşteri silinemez.");

            customer.AktifMi = false;
            _db.Entry(customer).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("silinenler")]
        public async Task<IActionResult> GetDeleted()
        {
            var deletedCustomers = await _db.Musteriler
                .Where(m => !m.AktifMi)
                .Select(m => new MusteriGetDto
                {
                    Id = m.Id,
                    TcKimlikNo = m.TcKimlikNo,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Telefon = m.Telefon,
                    Eposta = m.Eposta,
                    Adres = m.Adres,
                    DogumTarihi = m.DogumTarihi,
                    EhliyetNo = m.EhliyetNo,
                    EhliyetSinifi = m.EhliyetSinifi,
                    EhliyetAlisTarihi = m.EhliyetAlisTarihi,
                    ToplamKiralamaSayisi = m.Kiralamalar.Count(k => k.AktifMi)
                })
                .ToListAsync();

            return Ok(deletedCustomers);
        }

        [HttpPut("{id:int}/geri-yukle")]
        public async Task<IActionResult> Restore(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz müşteri ID.");

            var customer = await _db.Musteriler
                .Include(m => m.Kiralamalar)
                .FirstOrDefaultAsync(m => m.Id == id && !m.AktifMi);

            if (customer == null)
                return NotFound("Geri yüklenecek silinmiş müşteri bulunamadı.");

            customer.AktifMi = true;
            _db.Entry(customer).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(new MusteriGetDto
            {
                Id = customer.Id,
                TcKimlikNo = customer.TcKimlikNo,
                Ad = customer.Ad,
                Soyad = customer.Soyad,
                Telefon = customer.Telefon,
                Eposta = customer.Eposta,
                Adres = customer.Adres,
                DogumTarihi = customer.DogumTarihi,
                EhliyetNo = customer.EhliyetNo,
                EhliyetSinifi = customer.EhliyetSinifi,
                EhliyetAlisTarihi = customer.EhliyetAlisTarihi,
                ToplamKiralamaSayisi = customer.Kiralamalar.Count(k => k.AktifMi)
            });
        }
    }
}
