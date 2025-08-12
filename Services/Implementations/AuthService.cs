using AutoMapper;
using Data.DTOs;
using Data.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IConfigurationSection _jwtSettings;

        public AuthService(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _jwtSettings = _configuration.GetSection("JwtSettings");
        }

        public  Tokens CreateToken(Company company)
        {
            return  GenerateJWTTokens(company);
        }

        public  Tokens CreateRefreshToken(Company company)
        {
            return  GenerateJWTTokens(company);
        }

        public  Tokens GenerateJWTTokens(Company company)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var signingCredentials = GetSigningCredentials();
            var claims = GetClaims(company);
            var tokenOptions = GenerateTokenOptions(signingCredentials, claims);
            var accessToken = tokenHandler.WriteToken(tokenOptions);
            var refreshToken = GenerateRefreshToken();
            return new Tokens { AccessToken = accessToken, RefreshToken = refreshToken };
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var Key = Encoding.UTF8.GetBytes(_jwtSettings.GetSection("SecurityKey").Value);

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.GetSection("ValidIssuer").Value,
                ValidAudience = _jwtSettings.GetSection("ValidAudience").Value,
                IssuerSigningKey = new SymmetricSecurityKey(Key),
                ClockSkew = TimeSpan.Zero
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
            if (principal == null)
            {
                throw new SecurityTokenException("Invalid token");
            }
            JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
            if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }


            return principal;
        }

        private SigningCredentials GetSigningCredentials()
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.GetSection("SecurityKey").Value));
            return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        }

        private List<Claim> GetClaims(Company company)
        {
            
            var claims = new List<Claim>
            {
                new Claim("CompanyId", company.Id.ToString()),
                new Claim("LogoPath", company.LogoPath?.ToString() ?? ""),
                new Claim("NameArabic", company.NameArabic),
                new Claim("NameEnglish", company?.NameEnglish ?? ""),
                new Claim("Email", company.Email),
                new Claim("PhoneNumber", company?.PhoneNumber ?? ""),
                new Claim("IsVerified", company.IsVerified? "0" : "1"),
                
            };
            return claims;
        }

        private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
        {
            var tokenOptions = new JwtSecurityToken
            (
                issuer: _jwtSettings.GetSection("ValidIssuer").Value,
                audience: _jwtSettings.GetSection("ValidAudience").Value,
                claims: claims,
                expires: DateTime.Now.AddSeconds(Convert.ToDouble(_jwtSettings.GetSection("DurationInDays").Value)),
                signingCredentials: signingCredentials
            );
            return tokenOptions;
        }

        public bool IsTokenValid(string token)
        {
            try
            {
                var Key = Encoding.UTF8.GetBytes(_jwtSettings.GetSection("SecurityKey").Value);
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _jwtSettings.GetSection("ValidIssuer").Value,
                    ValidAudience = _jwtSettings.GetSection("ValidAudience").Value,
                    IssuerSigningKey = new SymmetricSecurityKey(Key),
                    ClockSkew = TimeSpan.Zero
                };
                var tokenHandler = new JwtSecurityTokenHandler();
                tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
                JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            { return false; }
        }

        public TokenClaims DecodeToken(string authorizationValue)
        {
            var headerValue = AuthenticationHeaderValue.Parse(authorizationValue);
            var parameter = headerValue.Parameter;
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(parameter);
            return new TokenClaims
            {
                CompanyId = int.Parse(token.Claims.First(x => x.Type == "CompanyId").Value),
                NameArabic = token.Claims.First(x => x.Type == "NameArabic").Value,
                NameEnglish = token.Claims.First(x => x.Type == "NameEnglish").Value,
                LogoPath = token.Claims.First(x => x.Type == "LogoPath").Value,
                PhoneNumber = token.Claims.First(x => x.Type == "PhoneNumber").Value,
                Email = token.Claims.First(x => x.Type == "email").Value,
                IsVerified = token.Claims.First(x => x.Type == "IsVerified").Value == "0" ? false : true,
            };
        }
    }
}
