using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DTOs
{
    public class Tokens
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
    public struct TokenValidation
    {
        public string AccessToken { get; set; }
    }
    public struct TokenClaims
    {
        public int CompanyId { get; set; }
        public string NameArabic { get; set; }
        public string NameEnglish { get; set; }
        public string LogoPath { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsVerified { get; set; }
        
    }
}
