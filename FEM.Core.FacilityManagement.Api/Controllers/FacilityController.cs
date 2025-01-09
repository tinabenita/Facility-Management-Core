using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.ResponseDTO;
using FEM.Core.FacilityManagement.Application.Services;
using FEM.Core.FacilityManagement.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace FEM.Core.FacilityManagement.Api.Controllers;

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
        var createdFacility = await _facilityServices.CreateFacility(requestFacilityDTO);
        return CreatedAtAction(nameof(GetFacilityById), new { facilityId = createdFacility.FacilityId }, createdFacility);
    }


    [HttpDelete("{facilityId}")]
    public async Task<IActionResult> DeleteFacility(Guid facilityId)
    {
        var deletedFacility = await _facilityServices.DeleteFacility(facilityId);
        if (!deletedFacility)
        {
            return NotFound();
        }
        return Ok(new
        {
            message = "Deleted Successfully!"
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Facility>>> GetFacilities()
    {
        return Ok(await _facilityServices.GetFacilities());
    }



    [HttpGet("{facilityId}")]
    public async Task<ActionResult<IEnumerable<Facility>>> GetFacilityById(Guid facilityId)
    {
        var facility = await _facilityServices.GetFacilityById(facilityId);
        if (facility == null)
        {
            return NotFound();
        }
        return Ok(facility);
    }

    [HttpGet("organization/{organizationId}")]
    public async Task<ActionResult<IEnumerable<Facility>>> GetFacilitiesByOrgId(Guid organizationId)
    {
        var orgFacility = await _facilityServices.GetFacilitiesByOrgId(organizationId);
        if (orgFacility == null)
        {
            return NotFound();
        }
        return Ok(orgFacility);
    }

    [HttpPut("{facilityId}")]
    public async Task<ActionResult<ResponseFacilityDTO>> UpdateFacility(Guid facilityId, [FromBody] RequestFacilityDTO requestFacilityDTO)
    {
        var updatedFacility = await _facilityServices.UpdateFacility(facilityId, requestFacilityDTO);
        if (updatedFacility == null)
        {
            return NotFound();
        }
        return Ok(updatedFacility);
    }


    [ProducesResponseType(typeof(List<Guid>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [HttpGet("facilityIds/{organizationId}")]
    public async Task<ActionResult<IEnumerable<Facility>>> GetFacilityIdsByOrgId(Guid organizationId)
    {
        var orgFacility = await _facilityServices.GetFacilitiesIdByOrgId(organizationId);
        if (orgFacility == null)
        {
            return NotFound("not found");
        }
        return Ok(orgFacility);
    }

}
