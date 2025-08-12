using AutoMapper;
using CompanyPortal.Api.Models;
using Data.DTOs;
using Data.Entities;
using DCH.Entities.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;
using Services.Interfaces;

namespace CompanyPortal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<ActionResult<Tokens>> Login([FromBody] LoginDTO loginDTO)
        {
            var tokens = await _accountService.LoginAsync(loginDTO);
            if (tokens == null)
                return BadRequest(new ApiResponse(400, "Invalid credentials or unverified account"));

            return Ok(tokens);
        }

        [AllowAnonymous]
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp([FromBody] CreateCompanyDTO signUpDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message, companyId) = await _accountService.SignUpAsync(signUpDTO);

            if (!success)
                return BadRequest(new ApiResponse(400, message));

            return Ok(new { Message = message, CompanyId = companyId, Data = signUpDTO });
        }

        [AllowAnonymous]
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken(Tokens tokens)
        {
            var newTokens = await _accountService.RefreshTokenAsync(tokens);
            if (newTokens == null)
                return BadRequest(new ApiResponse(400, "Try again"));

            return Ok(newTokens);
        }

        [AllowAnonymous]
        [HttpPost("ValidateToken")]
        public IActionResult TokenIsValid(TokenValidation token)
        {
            var isValid = _accountService.IsTokenValid(token.AccessToken);
            return Ok(new { isValid });
        }

        [HttpPost("Decrypt/{code}")]
        public IActionResult Decrypt(string code)
        {
            var decrypted = _accountService.Decrypt(code);
            return Ok(new { decrypted });
        }

        [AllowAnonymous]
        [HttpPost("SetPassword")]
        public async Task<IActionResult> SetPassword([FromBody] SetPasswordDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _accountService.SetPasswordAsync(model.CompanyId, model.NewPassword);

            if (!success)
                return BadRequest(new ApiResponse(400, "Failed to set password"));

            return Ok(new { Message = "Password set successfully. You can now log in." });
        }
    }
}
