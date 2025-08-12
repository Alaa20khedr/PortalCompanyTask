using Data.Entities;
using Data.Enums;
using Repository.Interfaces;
using Services.Helpers;
using Services.Interfaces;
using Services.Settings;
using Data.DTOs;

namespace Services.Implementations
{
    public class OtpCodeService:IOtpCodeService
    {
        private readonly IEmailService emailService;
        private readonly IUnitOfWork _unitOfWork;

        public OtpCodeService(IEmailService emailService, IUnitOfWork unitOfWork)
        {
            this.emailService = emailService;
            this._unitOfWork = unitOfWork;
        }

        private async Task SendOtpCodeAsync(string useremail, string otpText, string username, int companyId) {
            var mailRequest = new MailRequest()
            {
                Email = useremail,
                Subject = "Thanks for Registering : OTP",
                Body = HtmlHelper.HtmlEmailBody(username, otpText),
            };
            
            await emailService.SendEmailAsync(mailRequest);
        }

        public async Task RegenerateOtpAsync(GenerateOtpDTO generateOtp)
        {
            var trans = await _unitOfWork.BeginTransactionAsync();
            bool committed = false;
            try
            {
                var otpRepo = _unitOfWork.Repository<OtpCode>();
                var otps = await otpRepo
                    .FindAsync(o => o.CompanyId == generateOtp.CompanyId && !o.IsUsed && o.Expiration > DateTime.UtcNow);

                var now = DateTime.UtcNow;
                foreach (var otp in otps)
                {
                    otp.Expiration = now;
                }

                var newOtp = new OtpCode
                {
                    CompanyId = generateOtp.CompanyId,
                    Code = RandomGenerator.GenerateRandomNumber(6),
                    Expiration = DateTime.UtcNow.AddMinutes(5),
                    IsUsed = false
                };
                await otpRepo.AddAsync(newOtp);

                await _unitOfWork.CompleteAsync();
                await _unitOfWork.CommitTransactionAsync(trans);
                committed = true;

                await SendOtpCodeAsync(generateOtp.Companyemail, newOtp.Code, generateOtp.Companyname, generateOtp.CompanyId);
            }
            catch (Exception)
            {
                if (!committed)
                {
                    await _unitOfWork.RollbackTransactionAsync(trans);
                }
                throw;
            }
            
        }

        public async Task<OtpStatus> ValidateOtpCode(ValidateOtpDTO validateOtp)
        {
            var otp = (await _unitOfWork.Repository<OtpCode>().FindAsync(
                x => x.Code == validateOtp.OtpCode && 
                     x.CompanyId == validateOtp.CompanyId
                )).FirstOrDefault();
            if (otp == null) {
                return OtpStatus.Invalid;
            }
            if (otp.IsUsed)
            {
                return OtpStatus.Used;
            }
            if (otp.Expiration < DateTime.UtcNow) { 
                return OtpStatus.Expired;
            }

            if(otp.Code == validateOtp.OtpCode && otp.CompanyId == validateOtp.CompanyId)
            {
                otp.IsUsed = true;
                _unitOfWork.Repository<OtpCode>().Update(otp);
                await _unitOfWork.CompleteAsync();
                return OtpStatus.Valid;
            } else
            {
                return OtpStatus.Invalid;
            }
        }
    }
}
