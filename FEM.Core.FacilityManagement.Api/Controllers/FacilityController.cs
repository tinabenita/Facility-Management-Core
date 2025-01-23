using System.Security.Claims;
using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.ResponseDTO;
using FEM.Core.FacilityManagement.Application.Services;
using FEM.Core.FacilityManagement.Domain.Models;
using Microsoft.AspNetCore.Authorization;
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

    [Authorize(Roles = ("superadmin, customeradmin"))]
    [HttpPost("addFacility")]
    public async Task<IActionResult> CreateFacility([FromBody] RequestFacilityDTO requestFacilityDTO)
    {
        string userId = User.FindFirstValue("Id")!;

        var createdFacility = await _facilityServices.CreateFacility(userId, requestFacilityDTO);
        return CreatedAtAction(nameof(GetFacilityById), new { facilityId = createdFacility.FacilityId }, createdFacility);
    }


    [Authorize(Roles = ("superadmin, customeradmin"))]
    [HttpDelete("{facilityId}")]
    public async Task<IActionResult> DeleteFacility(Guid facilityId)
    {
        string userId = User.FindFirstValue("Id")!;
        var deletedFacility = await _facilityServices.DeleteFacility(userId, facilityId);
        if (deletedFacility == null)
        {
            return NotFound();
        }
        return Ok(new
        {
            message = $"{deletedFacility.Name} is Deleted Successfully!"
        });
    }

    [Authorize]
    [HttpGet("getAllFacilities")]
    public async Task<ActionResult<IEnumerable<ResponseFacilityDTO>>> GetFacilities()
    {
        return Ok(await _facilityServices.GetFacilities());
    }


    [Authorize]
    [HttpGet("getFacility/{facilityId}")]
    public async Task<ActionResult<ResponseFacilityDTO>> GetFacilityById(Guid facilityId)
    {
        var facility = await _facilityServices.GetFacilityById(facilityId);
        if (facility == null)
        {
            return NotFound();
        }
        return Ok(facility);
    }

    [Authorize]
    [HttpGet("organization/{organizationId}")]
    public async Task<ActionResult<IEnumerable<ResponseFacilityDTO>>> GetFacilitiesByOrgId(Guid organizationId)
    {
        var orgFacility = await _facilityServices.GetFacilitiesByOrgId(organizationId);
        if (orgFacility == null)
        {
            return NotFound();
        }
        return Ok(orgFacility);
    }

    [Authorize(Roles = ("superadmin, customeradmin"))]
    [HttpPut("updateFacility/{facilityId}")]
    public async Task<ActionResult<ResponseFacilityDTO>> UpdateFacility(Guid facilityId, [FromBody] RequestFacilityDTO requestFacilityDTO)
    {
        string userId = User.FindFirstValue("Id")!;
        var updatedFacility = await _facilityServices.UpdateFacility(userId, facilityId, requestFacilityDTO);
        if (updatedFacility == null)
        {
            return NotFound();
        }
        return Ok(updatedFacility);
    }


    [Authorize]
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

    [Authorize]
    [HttpGet("getTagetValues/{facilityId}")]
    [ProducesResponseType(typeof(ResponeTargetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]

    public async Task<ActionResult<ResponeTargetDto>> GetTargetsForFacility(Guid facilityId)
    {
        var facility = await _facilityServices.GetTargetFacility(facilityId);

        if(facility == null)
        {
            return NotFound("Facility not found");
        }

        return Ok(facility);
    }

    [Authorize]
    [HttpDelete("deleteByOrgId/{organizationId}")]
    [ProducesResponseType(typeof(List<ResponseDeleteByOrg>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ResponseDeleteByOrg>> DeleteFacilitiesByOrgId(Guid organizationId)
    {
        var facility = await _facilityServices.DeleteFacilitiesByOrgId(organizationId);

        if (facility == null)
        {
            return NotFound("Facility not found");
        }

        return Ok(facility);
    }
}
  