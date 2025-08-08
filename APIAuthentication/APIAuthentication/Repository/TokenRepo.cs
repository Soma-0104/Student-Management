using APIAuthentication.Core.IRepository;
using APIAuthentication.Models.Staff;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIAuthentication.Repository
{
    public class TokenRepo : ITokenRepo
    {
        private readonly IConfiguration _config;

        public TokenRepo(IConfiguration config)
        {
            _config = config;
        }

        public string CreateTokenForStaff(Staff staff)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier , staff.Id.ToString()),
                new Claim(ClaimTypes.Email , staff.Email)
                //new Claim(ClaimTypes.Name , staff.Staff_Name)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]?? "Mysecretkey123")
            );
            

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
