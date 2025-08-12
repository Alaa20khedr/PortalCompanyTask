using CompanyPortal.Api.Configuration;
using CompanyPortal.Configuration;
using CompanyPortal.Mapping;
using CompanyPortal.Middlewares;
using System.Linq;
using Microsoft.Extensions.FileProviders;
using System.IO;

namespace CompanyPortal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Database
            builder.Services.AddDbServices(builder.Configuration);

            // My Application Services
            builder.Services.AddApplicationServices(builder.Configuration);

            // Swagger
            builder.Services.AddSwaggerServices();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            builder.Services.AddAutoMapper(cfg => {
                cfg.AddProfile<MappingProfiles>();
            });
            builder.Services.AddJWTServices(builder.Configuration);
            var app = builder.Build();

            app.UseCors("AllowSpecificOrigins");
            
            app.UseStaticFiles(); 
            
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(builder.Environment.ContentRootPath, "Resources", "Images")),
                RequestPath = "/Resources/Images"
            });

           
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CompanyPortal");
                });
            }

            app.ConfigurExceptionHandler();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}