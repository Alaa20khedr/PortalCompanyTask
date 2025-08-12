using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DTOs
{
    public class ValidateOtpDTO
    {
        public string OtpCode { get; set; }
        public int CompanyId { get; set; }
    }

    public class GenerateOtpDTO
    {
        [Required]
        public string Companyemail { get; set; }
        [Required]
        public string Companyname { get; set; }
        [Required]
        public int CompanyId { get; set; }
    }
}
