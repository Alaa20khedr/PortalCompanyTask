using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class Company
    {
        public int Id { get; set; }
        public string NameArabic { get; set; }
        public string NameEnglish { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string WebsiteUrl { get; set; }
        public string LogoPath { get; set; } 
        public bool IsVerified { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public string PasswordHash { get; set; } 
        public virtual ICollection<OtpCode> OtpCodes { get; set; }
        public virtual ICollection<CompanyRefreshToken> CompanyRefreshTokens { get; set; }
    }

}
