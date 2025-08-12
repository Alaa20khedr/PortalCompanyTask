
using AutoMapper;
using Data.DTOs;
using Data.Entities;

namespace CompanyPortal.Mapping
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            #region Security

            CreateMap<CompanysRefreshTokensCreateDTO, CompanyRefreshToken>();
            CreateMap<CreateCompanyDTO, Company>();

            
            #endregion
        }
    }
}
