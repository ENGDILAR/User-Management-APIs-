using ApostropheTask.Helpers;
using ApostropheTask.Models.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApostropheTask.Services
{
    public class TokenService
    {
    private readonly JWTOptions _opts;

        public TokenService(IOptions<JWTOptions>opts)
        {
            _opts = opts.Value;
        }

        public string GenerateToken(clsUser user)
        {
            var calims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.Email),
                new Claim(ClaimTypes.Role,user.role.ToString()),
                new Claim("UId",user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
            };
            var key = Encoding.UTF8.GetBytes(_opts.SigningKey);
            var SigningKey = new SymmetricSecurityKey(key);
            var creds = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken
                (
                issuer:_opts.Issuer,
                audience: _opts.Audience,
                claims: calims,
                expires:DateTime.UtcNow.AddMinutes(_opts.LifetimeInMinutes),
                signingCredentials: creds
                
                );

            var FinalToken = new JwtSecurityTokenHandler().WriteToken(token);

            return FinalToken ;
        }
    }
}
