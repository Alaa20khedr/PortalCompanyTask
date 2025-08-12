using Data.DTOs;
using Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interfaces
{
    public interface IOtpCodeService
    {
        Task<OtpStatus> ValidateOtpCode(ValidateOtpDTO validateOtp);
        Task RegenerateOtpAsync(GenerateOtpDTO generateOtp);
    }
}
