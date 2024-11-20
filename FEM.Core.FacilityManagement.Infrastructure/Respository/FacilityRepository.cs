using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.Interface;
using FEM.Core.FacilityManagement.Domain.Models;
using FEM.Core.FacilityManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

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

    public async Task<Facility> CreateFacility(RequestFacilityDTO requestFacilityDTO)
    {

        Facility facility = new Facility
        {
            FacilityId = Guid.NewGuid(),
            Name = requestFacilityDTO.Name,
            City = requestFacilityDTO.City,
            Country = requestFacilityDTO.Country,
            StreetAddress = requestFacilityDTO.StreetAddress,
            Pincode = requestFacilityDTO.Pincode,
            OrganizationId = requestFacilityDTO.OrganizationId
        };

        await _appDbContext.Facilities.AddAsync(facility);

        await _appDbContext.SaveChangesAsync();

        return facility;
        
    }

    public async Task<IEnumerable<Facility>> DeleteFacility(Guid FacilityId)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Facility>> GetFacilities()
    {
        throw new NotImplementedException();
    }

    public async Task<Facility> GetFacilityById(Guid FacilityId)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Facility>> UpdateFacility(Guid FacilityId, RequestFacilityDTO requestFacilityDTO)
    {
        throw new NotImplementedException();
    }
}
