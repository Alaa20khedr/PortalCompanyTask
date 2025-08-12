using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;


namespace CompanyPortal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
   
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [AllowAnonymous]
        [HttpPost("upload")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload(IFormFile file, [FromQuery] int? companyId)
        {
            var path = await _companyService.UploadCompanyLogoAsync(file, companyId);
            return Ok(new { path });
        }

        [HttpGet("Hi")]
        public ActionResult HI()
        {
            return Ok(new { Message = "This is hi" });
        }

    }
}
