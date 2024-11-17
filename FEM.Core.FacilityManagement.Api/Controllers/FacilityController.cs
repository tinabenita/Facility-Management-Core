using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.Interface;
using FEM.Core.FacilityManagement.Application.Services;
using FEM.Core.FacilityManagement.Infrastructure.Respository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FEM.Core.FacilityManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacilityController : ControllerBase
    {
        private readonly FacilityServices _facilityServices;

        public FacilityController(FacilityServices facilityServices)
        {
            _facilityServices = facilityServices;
        }

        [HttpPost]
        public async Task<IActionResult> CreateFacility([FromBody] RequestFacilityDTO requestFacilityDTO)
        {
            return Ok();
        }
    }
}
