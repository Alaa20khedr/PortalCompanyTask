using Data.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IAccountService
    {
        Task<Tokens> LoginAsync(LoginDTO loginDTO);
        Task<(bool Success, string Message, int? CompanyId)> SignUpAsync(CreateCompanyDTO signUpDTO);
        Task<Tokens> RefreshTokenAsync(Tokens tokens);
        bool IsTokenValid(string accessToken);
        string Decrypt(string code);
        Task<bool> SetPasswordAsync(int companyId, string newPassword);
    }
}
