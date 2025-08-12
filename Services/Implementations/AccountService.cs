using AutoMapper;
using Data.DTOs;
using Data.Entities;
using DCH.Entities.Helpers;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;
using Services.Interfaces;


namespace Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthService _authManager;
        private readonly IOtpCodeService _otpService;

        public AccountService(IUnitOfWork unitOfWork, IMapper mapper, IAuthService authManager, IOtpCodeService otpService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authManager = authManager;
            _otpService = otpService;
        }

        public async Task<Tokens> LoginAsync(LoginDTO loginDTO)
        {
            var encryptedPassword = EncryptString.Encrypt(loginDTO.Password);
            var company = (await _unitOfWork.Repository<Company>()
                .FindAsync(x => x.Email == loginDTO.Email && x.PasswordHash == encryptedPassword))
                .FirstOrDefault();

            if (company == null || !company.IsVerified)
                return null;

            var tokens = _authManager.CreateToken(company);
            if (tokens == null)
                return null;

            var refreshTokenEntity = _mapper.Map<CompanyRefreshToken>(new CompanysRefreshTokensCreateDTO
            {
                CompanyId = company.Id,
                RefreshToken = tokens.RefreshToken,
                IsActive = true
            });

            await _unitOfWork.Repository<CompanyRefreshToken>().AddAsync(refreshTokenEntity);
            await _unitOfWork.CompleteAsync();

            return tokens;
        }
        public async Task<Tokens> RefreshTokenAsync(Tokens tokens)
        {
            var principal = _authManager.GetPrincipalFromExpiredToken(tokens.AccessToken);
            if (principal == null)
                return null;

            var companyIdStr = principal.Claims.FirstOrDefault(c => c.Type == "CompanyId")?.Value;
            if (!int.TryParse(companyIdStr, out var companyId))
                return null;

            var savedRefreshToken = (await _unitOfWork.Repository<CompanyRefreshToken>()
                .FindAsync(
                    x => x.CompanyId == companyId && x.RefreshToken == tokens.RefreshToken,
                    include: q => q.Include(x => x.Company)))
                .FirstOrDefault();

            if (savedRefreshToken == null)
                return null;

            var newTokens = _authManager.CreateRefreshToken(savedRefreshToken.Company);
            if (newTokens == null)
                return null;

            var newRefreshTokenEntity = _mapper.Map<CompanyRefreshToken>(new CompanysRefreshTokensCreateDTO
            {
                CompanyId = companyId,
                RefreshToken = newTokens.RefreshToken,
                IsActive = true
            });

            _unitOfWork.Repository<CompanyRefreshToken>().Delete(savedRefreshToken);
            await _unitOfWork.Repository<CompanyRefreshToken>().AddAsync(newRefreshTokenEntity);
            await _unitOfWork.CompleteAsync();

            return newTokens;
        }

        public bool IsTokenValid(string accessToken)
        {
            return _authManager.IsTokenValid(accessToken);
        }

        public string Decrypt(string code)
        {
            return EncryptString.Decrypt(code);
        }

        public async Task<bool> IsEmailTakenAsync(string email)
        {
            var existing = await _unitOfWork.Repository<Company>()
                .FindAsync(c => c.Email.ToLower() == email.ToLower());
            return existing.Any();
        }

        public async Task<(bool Success, string Message, int? CompanyId)> SignUpAsync(CreateCompanyDTO signUpDTO)
        {
            if (await IsEmailTakenAsync(signUpDTO.Email))
                return (false, "Email is already registered", null);

            var company = _mapper.Map<Company>(signUpDTO);

            company.IsVerified = false;
            company.CreatedAt = DateTime.UtcNow;

            company.PasswordHash = null;

            await _unitOfWork.Repository<Company>().AddAsync(company);
            await _unitOfWork.CompleteAsync();

             await _otpService.RegenerateOtpAsync(new GenerateOtpDTO() { 
                Companyemail = company.Email,
                CompanyId = company.Id,
                Companyname = company.NameEnglish
            });

            return (true, "Registration successful, OTP sent to email", company.Id);
        }

        public async Task<bool> SetPasswordAsync(int companyId, string newPassword)
        {
            var company = (await _unitOfWork.Repository<Company>()
                .FindAsync(c => c.Id == companyId))
                .FirstOrDefault();

            if (company == null) return false;

            company.PasswordHash = EncryptString.Encrypt(newPassword);
            company.IsVerified = true;

            await _unitOfWork.CompleteAsync();
            return true;
        }

    }
}
