using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

    public Task<Facility> CreateFacility(RequestFacilityDTO requestFacilityDTO)
    {
        return _facilityRepository.CreateFacility(requestFacilityDTO);
    }

    public Task<IEnumerable<Facility>> DeleteFacility(Guid FacilityId)
    {
        return _facilityRepository.DeleteFacility(FacilityId);
    }

    public Task<IEnumerable<Facility>> GetFacilities()
    {
        return _facilityRepository.GetFacilities();
    }

    public Task<Facility> GetFacilityById(Guid FacilityId)
    {
        return _facilityRepository.GetFacilityById(FacilityId);
    }

    public Task<IEnumerable<Facility>> UpdateFacility(Guid FacilityId, RequestFacilityDTO requestFacilityDTO)
    {
        return _facilityRepository.UpdateFacility(FacilityId, requestFacilityDTO);
    }
}
