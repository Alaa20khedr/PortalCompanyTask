using Data.DTOs;
using Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IAuthService
    {
        Tokens CreateToken(Company company);
        Tokens CreateRefreshToken(Company company);
        Tokens GenerateJWTTokens(Company company);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
        bool IsTokenValid(string token);
        TokenClaims DecodeToken(string authorizationValue);
    }

}
