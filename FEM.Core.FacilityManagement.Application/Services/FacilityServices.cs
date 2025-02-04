using System.Net.Http.Headers;
using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.Extensions;
using FEM.Core.FacilityManagement.Application.Interface;
using FEM.Core.FacilityManagement.Application.ResponseDTO;
using FEM.Core.FacilityManagement.Domain.Models;

namespace FEM.Core.FacilityManagement.Application.Services;

public class FacilityServices
{
    private readonly IFacilityRepository _facilityRepository;

    public FacilityServices(IFacilityRepository facilityRepository)
    {
        _facilityRepository = facilityRepository;
    }

    public async Task<ResponseFacilityDTO> CreateFacility(string userId, RequestFacilityDTO requestFacilityDTO)
    {
        var existingFacility = await _facilityRepository.GetFacilityByName(requestFacilityDTO.Name.ToLower());

        if (existingFacility != null)
        {
            throw new ConflictException("An facility with this name already exists.");
        }

        if (requestFacilityDTO.TargetB < requestFacilityDTO.TargetA)
            throw new ConflictException("Target B should be greater than Target A");

        Facility newFacility = new Facility
        {
            LowercaseName = requestFacilityDTO.Name.ToLower(),
            Name = requestFacilityDTO.Name,
            StreetAddress = requestFacilityDTO.StreetAddress,
            City = requestFacilityDTO.City,
            Country = requestFacilityDTO.Country,
            PinCode = requestFacilityDTO.PinCode,
            OrganizationId = requestFacilityDTO.OrganizationId,
            CreatedUser = Guid.Parse(userId),
            UpdatedUser = Guid.Parse(userId),
            UpdatedAt = DateTime.UtcNow,
            TargetA = requestFacilityDTO.TargetA,
            TargetB = requestFacilityDTO.TargetB,
            IsActive = true

        };

        var facility =  await _facilityRepository.CreateFacility(newFacility);

        return new ResponseFacilityDTO
        {
            FacilityId = facility.FacilityId,
            Name = facility.Name,
            StreetAddress = facility.StreetAddress,
            City = facility.City,
            Country = facility.Country,
            PinCode = facility.PinCode,
            OrganizationId = facility.OrganizationId,
            TargetA = facility.TargetA,
            TargetB = facility.TargetB,
        };
    }

    public async Task<ResponseFacilityDTO> DeleteFacility(string userId, Guid facilityId)
    {
        var facility = await _facilityRepository.GetFacilityById(facilityId);
        if (facility == null) 
            return null; 

        
        var deletedFacility = await _facilityRepository.DeleteFacility(userId,facilityId);

        return new ResponseFacilityDTO
        {
            Name = deletedFacility.Name,
        };
       
    }

    public async Task<List<string>> DeleteFacilitiesByOrgId(Guid organizationId)
    {
        return await _facilityRepository.DeleteFacilityByOrgId(organizationId);
    }

    public async Task<IEnumerable<ResponseFacilityDTO>> GetFacilities()
    {
        var facilities = await _facilityRepository.GetFacilities();
        return facilities.Select(facility => new ResponseFacilityDTO
        {
            FacilityId = facility.FacilityId,
            Name = facility.Name,
            StreetAddress = facility.StreetAddress,
            City = facility.City,
            Country = facility.Country,
            PinCode = facility.PinCode,
            OrganizationId = facility.OrganizationId,
            TargetA = facility.TargetA,
            TargetB = facility.TargetB
        });
    }

    public async Task<ResponseFacilityDTO> GetFacilityById(Guid facilityId)
    {
        var facility = await _facilityRepository.GetFacilityById(facilityId);

        if(facility == null)
            return null;

        var response = new ResponseFacilityDTO
        {
            FacilityId = facility.FacilityId,
            Name = facility.Name,
            StreetAddress = facility.StreetAddress,
            City = facility.City,
            Country = facility.Country,
            PinCode = facility.PinCode,
            OrganizationId = facility.OrganizationId,
            TargetA = facility.TargetA,
            TargetB = facility.TargetB
        };

        return response;
    }


    public async Task<ResponeTargetDto> GetTargetFacility(Guid facilityId)
    {
        var facility = await _facilityRepository.GetTargetFacility(facilityId);

        if(facility == null)
        {
            return null;
        }

        var resposne = new ResponeTargetDto
        {
            FacilityId = facility.FacilityId,
            TargetA = facility.TargetA,
            TargetB = facility.TargetB
        };
        return resposne;
    }

    public async Task<List<ResponseFacilityDTO>> GetFacilitiesByOrgId(Guid organizationId)
    {
        var facilitiesByOrgId = await _facilityRepository.GetFacilitiesByOrgId(organizationId);

        if (facilitiesByOrgId == null)
            return null;

        return facilitiesByOrgId.Select(facility => new ResponseFacilityDTO
        {
            FacilityId = facility.FacilityId,
            Name = facility.Name,
            StreetAddress = facility.StreetAddress,
            City = facility.City,
            Country = facility.Country,
            PinCode = facility.PinCode,
            OrganizationId = facility.OrganizationId,
            TargetA = facility.TargetA,
            TargetB = facility.TargetB
        }).ToList();

    }

    public async Task<ResponseFacilityDTO> UpdateFacility(string userId, Guid facilityId, RequestFacilityDTO requestFacilityDTO)
    {
        var facility = await _facilityRepository.GetFacilityById(facilityId);

        if (facility == null)
        {
            return null;
        }

        var existingFacility = await _facilityRepository.GetFacilityByName(requestFacilityDTO.Name.ToLower());
        if (existingFacility != null && existingFacility.FacilityId != facility.FacilityId)
        {
            throw new ConflictException("An facility with this name already exists.");
        }

        if (requestFacilityDTO.TargetB < requestFacilityDTO.TargetA)
            throw new ConflictException("Target B should be greater than Target A");
        facility.LowercaseName = requestFacilityDTO.Name.ToLower();
        facility.Name = requestFacilityDTO.Name;
        facility.StreetAddress = requestFacilityDTO.StreetAddress;
        facility.City = requestFacilityDTO.City;
        facility.Country = requestFacilityDTO.Country;
        facility.PinCode = requestFacilityDTO.PinCode;
        facility.OrganizationId = requestFacilityDTO.OrganizationId;
        facility.CreatedUser = Guid.Parse(userId);
        facility.UpdatedUser = Guid.Parse(userId);
        facility.UpdatedAt = DateTime.UtcNow;
        facility.TargetA = requestFacilityDTO.TargetA;
        facility.TargetB = requestFacilityDTO.TargetB;

        // Update the facility in the repository
        var updatedFacility = await _facilityRepository.UpdateFacility(facilityId, facility);

        return new ResponseFacilityDTO
        {
            FacilityId = updatedFacility.FacilityId,
            Name = updatedFacility.Name,
            StreetAddress = updatedFacility.StreetAddress,
            City = updatedFacility.City,
            Country = updatedFacility.Country,
            PinCode = updatedFacility.PinCode,
            OrganizationId = updatedFacility.OrganizationId,
            TargetA = updatedFacility.TargetA,
            TargetB = updatedFacility.TargetB
        };
    }

    public async Task<List<Guid>> GetFacilitiesIdByOrgId(Guid organizationId)
    {
        var facility = await _facilityRepository.GetFacilityIdsByOrgId(organizationId);

        return facility;

    }
}
