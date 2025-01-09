using FEM.Core.FacilityManagement.Application.Interface;
using FEM.Core.FacilityManagement.Domain.Models;
using FEM.Core.FacilityManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FEM.Core.FacilityManagement.Infrastructure.Respository;

internal class FacilityRepository : IFacilityRepository
{

    private readonly AppDbContext _appDbContext;

    public FacilityRepository(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<Facility> CreateFacility(Facility facility)
    {

        await _appDbContext.Facilities.AddAsync(facility);

        await _appDbContext.SaveChangesAsync();

        return facility;

    }

    public async Task<bool> DeleteFacility(Guid FacilityId)
    {
        var facility = await _appDbContext.Facilities.FindAsync(FacilityId);
        if (facility == null) return false;

        _appDbContext.Facilities.Remove(facility);
        await _appDbContext.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Facility>> GetFacilities()
    {
        return await _appDbContext.Facilities.ToListAsync();
    }

    public async Task<Facility> GetFacilityById(Guid FacilityId)
    {
        return await _appDbContext.Facilities.FindAsync(FacilityId);
    }

    public async Task<List<Facility>> GetFacilitiesByOrgId(Guid OrganizationId)
    {
        return await _appDbContext.Facilities.Where(f => f.OrganizationId == OrganizationId).ToListAsync();
    }

    public async Task<Facility> UpdateFacility(Guid FacilityId, Facility updatedFacility)
    {
        var facility = await _appDbContext.Facilities.FindAsync(FacilityId);
        if (facility == null) return null;

        // Update fields
        _appDbContext.Entry(facility).CurrentValues.SetValues(updatedFacility);

        await _appDbContext.SaveChangesAsync();
        return facility;
    }

    public async Task<List<Guid>> GetFacilityIdsByOrgId(Guid orgId)
    {
        return await _appDbContext.Facilities.Where(a => a.OrganizationId == orgId).Select(x => x.FacilityId).ToListAsync();
    }
}
