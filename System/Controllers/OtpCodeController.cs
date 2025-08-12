using CompanyPortal.Api.Models;
using Data.DTOs;
using Data.Enums;
using DCH.v2.ActionFilters.FilterAttributeCreate;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using System.Threading.Tasks;

namespace CompanyPortal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OtpCodeController : ControllerBase
    {
        private readonly IOtpCodeService _otpCodeService;

        public OtpCodeController(IOtpCodeService otpCodeService)
        {
            _otpCodeService = otpCodeService;
        }

        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("GenerateOtp")]
        public async Task<IActionResult> GenerateOtp([FromBody] GenerateOtpDTO form)
        {
            await _otpCodeService.RegenerateOtpAsync(form);
            return Ok(new ApiResponse(200, "OTP has been generated and sent to email."));
        }

        [ServiceFilter(typeof(ValidationFilterAttribute))]
        [HttpPost("ValidateOtp")]
        public async Task<IActionResult> ValidateOtp([FromBody] ValidateOtpDTO form)
        {
            return await _otpCodeService.ValidateOtpCode(form) switch
            {
                OtpStatus.Valid => Ok(new ApiResponse(200, "Otp Is Valid!")),
                OtpStatus.Invalid => BadRequest(new ApiResponse(400, "Invalid OTP Code")),
                OtpStatus.Used => BadRequest(new ApiResponse(400, "Invalid OTP Code")),
                OtpStatus.Expired => BadRequest(new ApiResponse(400, "Invalid OTP Code")),
                _ => StatusCode(500, new ApiResponse(500, "Something went wrong please try again"))
            };
            
        }
    }
}
