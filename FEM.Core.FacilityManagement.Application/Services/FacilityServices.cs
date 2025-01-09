using FEM.Core.FacilityManagement.Application.DTO;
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

    public async Task<Facility> CreateFacility(RequestFacilityDTO requestFacilityDTO)
    {
        Facility newFacility = new Facility
        {
            Name = requestFacilityDTO.Name,
            StreetAddress = requestFacilityDTO.StreetAddress,
            City = requestFacilityDTO.City,
            Country = requestFacilityDTO.Country,
            Pincode = requestFacilityDTO.PinCode,
            OrganizationId = requestFacilityDTO.OrganizationId,
        };

        return await _facilityRepository.CreateFacility(newFacility);
    }

    public async Task<bool> DeleteFacility(Guid FacilityId)
    {
        var deletedFacility = await _facilityRepository.GetFacilityById(FacilityId);
        if (deletedFacility == null) { return false; }

        return await _facilityRepository.DeleteFacility(FacilityId);
    }

    public async Task<IEnumerable<Facility>> GetFacilities()
    {
        return await _facilityRepository.GetFacilities();
    }

    public async Task<Facility> GetFacilityById(Guid FacilityId)
    {
        return await _facilityRepository.GetFacilityById(FacilityId);
    }

    public async Task<List<Facility>> GetFacilitiesByOrgId(Guid OrganizationId)
    {
        return await _facilityRepository.GetFacilitiesByOrgId(OrganizationId);
    }

    public async Task<ResponseFacilityDTO> UpdateFacility(Guid FacilityId, RequestFacilityDTO requestFacilityDTO)
    {
        // Fetch the facility by ID
        var facility = await _facilityRepository.GetFacilityById(FacilityId);

        if (facility == null)
        {
            return null;
        }

        // Update entity fields from DTO
        facility.Name = requestFacilityDTO.Name;
        facility.StreetAddress = requestFacilityDTO.StreetAddress;
        facility.City = requestFacilityDTO.City;
        facility.Country = requestFacilityDTO.Country;
        facility.Pincode = requestFacilityDTO.PinCode;
        facility.OrganizationId = requestFacilityDTO.OrganizationId;

        // Update the facility in the repository
        var updatedFacility = await _facilityRepository.UpdateFacility(FacilityId, facility);

        return new ResponseFacilityDTO
        {
            Name = requestFacilityDTO.Name,
            StreetAddress = requestFacilityDTO.StreetAddress,
            City = requestFacilityDTO.City,
            Country = requestFacilityDTO.Country,
            PinCode = requestFacilityDTO.PinCode,
            organizationId = requestFacilityDTO.OrganizationId
        };
    }

    public async Task<List<Guid>> GetFacilitiesIdByOrgId(Guid orgId)
    {
        var facility = await _facilityRepository.GetFacilityIdsByOrgId(orgId);

        return facility;

    }
}
