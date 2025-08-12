using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DTOs
{
    public class CompanysRefreshTokensCreateDTO
    {
        public int CompanyId { get; set; }
        public string RefreshToken { get; set; }
        public bool IsActive { get; set; }
    }

    public class CompanyRefreshTokensCreateDTO
    {
        [Required]
        public int CompanyId { get; set; }
        [Required]
        public string RefreshToken { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
