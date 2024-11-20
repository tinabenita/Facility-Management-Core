using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.Interface;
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
        Facility facility = new Facility
        {

    }

    public async Task<IEnumerable<Facility>> DeleteFacility(Guid FacilityId) //done
    {
        return await _facilityRepository.DeleteFacility(FacilityId);
    }

    public async Task<IEnumerable<Facility>> GetFacilities() //done
    {
        return await _facilityRepository.GetFacilities();
    }

    public async Task<Facility> GetFacilityById(Guid FacilityId) //done
    {
        return await _facilityRepository.GetFacilityById(FacilityId);
    }

    public async Task<IEnumerable<Facility>> UpdateFacility(Guid FacilityId, RequestFacilityDTO requestFacilityDTO)
    {
        return await _facilityRepository.UpdateFacility(FacilityId, requestFacilityDTO);
    }
}
