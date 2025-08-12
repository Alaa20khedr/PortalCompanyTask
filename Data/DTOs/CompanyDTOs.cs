using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.DTOs
{
    public class CreateCompanyDTO
    {
        [Required(ErrorMessage = "Company Arabic Name is required")]
        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; }

        [Url(ErrorMessage = "Invalid Website URL")]
        public string WebsiteUrl { get; set; }

        public string LogoPath { get; set; }
    }
}
