using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.Interface;
using FEM.Core.FacilityManagement.Domain.Models;

namespace FEM.Core.FacilityManagement.Application.Services;

public class FacilityServices : IFacilityRepository
{
    private readonly IFacilityRepository _facilityRepository;

    public FacilityServices(IFacilityRepository facilityRepository)
    {
        _facilityRepository = facilityRepository;
    }

    public async Task<Facility> CreateFacility(RequestFacilityDTO requestFacilityDTO)
    {
        return await _facilityRepository.CreateFacility(requestFacilityDTO);
    }

    public async Task<IEnumerable<Facility>> DeleteFacility(Guid FacilityId)
    {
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

    public async Task<IEnumerable<Facility>> UpdateFacility(Guid FacilityId, RequestFacilityDTO requestFacilityDTO)
    {
        return await _facilityRepository.UpdateFacility(FacilityId, requestFacilityDTO);
    }
}
