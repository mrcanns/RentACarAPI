using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACarAPI.Data;
using RentACarAPI.DTOs;
using RentACarAPI.Helpers;
using RentACarAPI.Models;

namespace RentACarAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDataContext _db;
        private readonly IPasswordHasher _passwordHasher;
        private readonly JwtTokenHelper _jwtHelper;

        public AuthController(
            AppDataContext db,
            IPasswordHasher passwordHasher,
            JwtTokenHelper jwtHelper)
        {
            _db = db;
            _passwordHasher = passwordHasher;
            _jwtHelper = jwtHelper;
        }

        [AllowAnonymous]
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(UserInsertDto dto)
        {
            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            string trimmedName = dto.Name.Trim();

            if (string.IsNullOrEmpty(trimmedName) || string.IsNullOrEmpty(normalizedEmail))
                return BadRequest("Ad ve e-posta alanları boş olamaz.");

            bool emailExists = await _db.Users.AnyAsync(u => u.Email == normalizedEmail);
            if (emailExists)
                return BadRequest("Bu e-posta adresi ile daha önce kayıt olunmuş.");

            byte[] saltBytes = _passwordHasher.GenerateSalt();

            var user = new User
            {
                Name = trimmedName,
                Email = normalizedEmail,
                PasswordSalt = Convert.ToBase64String(saltBytes),
                PasswordHash = _passwordHasher.Hash(dto.Password, saltBytes),
                Role = "User",
                IsActive = true
            };

            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();

            var response = new UserGetDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, response);
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            if (string.IsNullOrEmpty(normalizedEmail) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("E-posta ve şifre alanları zorunludur.");

            var user = await _db.Users
                .SingleOrDefaultAsync(u => u.Email == normalizedEmail && u.IsActive);

            if (user == null)
                return BadRequest("Kullanıcı bilgileri hatalı.");

            bool isValid = _passwordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt);
            if (!isValid)
                return BadRequest("Kullanıcı bilgileri hatalı.");

            var (token, expiresAt) = _jwtHelper.GenerateToken(user.Id, user.Email, user.Role);

            var response = new AuthResponseDto
            {
                Token = token,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                ExpiresAt = expiresAt
            };

            return Ok(response);
        }

        [Authorize]
        [HttpGet("kullanicilar")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _db.Users
                .Where(u => u.IsActive)
                .Select(u => new UserGetDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role
                })
                .ToListAsync();

            return Ok(users);
        }

        [Authorize]
        [HttpGet("kullanicilar/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _db.Users
                .Where(u => u.Id == id && u.IsActive)
                .Select(u => new UserGetDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");

            return Ok(user);
        }

        [Authorize]
        [HttpPut("kullanicilar/{id:int}")]
        public async Task<IActionResult> UpdateUser(int id, UserUpdateDto dto)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kullanıcı ID.");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsActive);
            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");

            if (dto.Role != "User" && dto.Role != "Admin")
                return BadRequest("Rol yalnızca 'User' veya 'Admin' olabilir.");

            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            bool emailInUse = await _db.Users.AnyAsync(u => u.Email == normalizedEmail && u.Id != id);
            if (emailInUse)
                return BadRequest("Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.");

            user.Name = dto.Name.Trim();
            user.Email = normalizedEmail;
            user.Role = dto.Role;

            _db.Entry(user).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(new UserGetDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            });
        }

        [Authorize]
        [HttpDelete("kullanicilar/{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kullanıcı ID.");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsActive);
            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");

            user.IsActive = false;
            _db.Entry(user).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [Authorize]
        [HttpGet("kullanicilar/silinenler")]
        public async Task<IActionResult> GetDeletedUsers()
        {
            var deletedUsers = await _db.Users
                .Where(u => !u.IsActive)
                .Select(u => new UserGetDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role
                })
                .ToListAsync();

            return Ok(deletedUsers);
        }

        [Authorize]
        [HttpPut("kullanicilar/{id:int}/geri-yukle")]
        public async Task<IActionResult> RestoreUser(int id)
        {
            if (id <= 0)
                return BadRequest("Geçersiz kullanıcı ID.");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && !u.IsActive);
            if (user == null)
                return NotFound("Geri yüklenecek silinmiş kullanıcı bulunamadı.");

            user.IsActive = true;
            _db.Entry(user).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(new UserGetDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("rol-degistir/{id:int}")]
        public async Task<IActionResult> ChangeRole(int id, [FromQuery] string role = "User")
        {
            if (id <= 0 || (role != "User" && role != "Admin"))
                return BadRequest("Geçersiz ID veya rol.");

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id && u.IsActive);
            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");

            user.Role = role;
            _db.Entry(user).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(new UserGetDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            });
        }
    }
}
