using CompanyPortal.Mapping;
using DCH.v2.ActionFilters.FilterAttributeCreate;
using Repository.Implementations;
using Repository.Interfaces;
using Services.Implementations;
using Services.Interfaces;
using Services.Settings;

namespace CompanyPortal.Configuration
{
    public static class AddApplicationServicesConfiguration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.Configure<EmailSettings>(config.GetSection("EmailSettings"));
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IOtpCodeService, OtpCodeService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ICompanyService, CompanyService>();
            // this is for validating the modalState
            services.AddScoped<ValidationFilterAttribute>();
            

            return services;
        }
    }
}
