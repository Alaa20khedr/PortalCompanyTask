using Data.Entities;
using Microsoft.AspNetCore.Http;
using Repository.Interfaces;
using Services.Helpers;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Implementations
{
    public class CompanyService: ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompanyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string> UploadCompanyLogoAsync(IFormFile file, int? companyId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is required");

            string savedPath = Services.Helpers.Upload.SaveFileToResources(file, "Images");

            if (companyId.HasValue)
            {
                var company = await _unitOfWork.Repository<Company>().GetByIdAsync(companyId.Value);
                if (company != null)
                {
                    if (!string.IsNullOrEmpty(company.LogoPath))
                    {
                        var oldFileFullPath = Path.Combine("Resources", company.LogoPath); // Adjust if needed
                        Upload.DeleteFile(oldFileFullPath);
                    }
                    company.LogoPath = savedPath;
                    _unitOfWork.Repository<Company>().Update(company);
                    await _unitOfWork.CompleteAsync();
                }
            }

            return savedPath;
        }
    }
}
