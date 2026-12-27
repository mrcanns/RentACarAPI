using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RentACarAPI.Helpers
{
    public class JwtTokenHelper
    {
        private readonly IConfiguration _configuration;

        public JwtTokenHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public (string Token, DateTime ExpiresAt) GenerateToken(int id, string email, string role)
        {
            string secret = _configuration["JwtSettings:SecretKey"]
                ?? throw new InvalidOperationException("JwtSettings:SecretKey yapılandırılmamış.");

            byte[] secretKey = Encoding.ASCII.GetBytes(secret);
            int expiryMinutes = Convert.ToInt32(_configuration["JwtSettings:ExpiryInMinutes"] ?? "60");
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var claims = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim("Id", id.ToString()),
                new Claim(ClaimTypes.Role, role)
            });

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                Expires = expiresAt,
                Subject = claims,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(secretKey),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(descriptor);
            return (handler.WriteToken(token), expiresAt);
        }
    }
}
