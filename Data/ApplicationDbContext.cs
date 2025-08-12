using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }
        public DbSet<CompanyRefreshToken> CompanyRefreshTokens { get; set; }

    }
}
