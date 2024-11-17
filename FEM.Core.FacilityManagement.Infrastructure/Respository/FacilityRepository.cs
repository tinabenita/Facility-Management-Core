using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.Interface;
using FEM.Core.FacilityManagement.Domain.Models;
using FEM.Core.FacilityManagement.Infrastructure.Data;

namespace FEM.Core.FacilityManagement.Infrastructure.Respository;

internal class FacilityRepository : IFacilityRepository
{

    private readonly AppDbContext _appDbContext;
    //private readonly IFacilityRepository _facilityRepository;

    public FacilityRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;   
        //_facilityRepository = facilityRepository;
    }

    public Task<IEnumerable<Facility>> CreateFacility(RequestFacilityDTO requestFacilityDTO)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Facility>> DeleteFacility(Guid FacilityId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Facility>> GetFacilities()
    {
        throw new NotImplementedException();
    }

    public Task<Facility> GetFacilityById(Guid FacilityId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Facility>> UpdateFacility(Guid FacilityId, RequestFacilityDTO requestFacilityDTO)
    {
        throw new NotImplementedException();
    }
}
