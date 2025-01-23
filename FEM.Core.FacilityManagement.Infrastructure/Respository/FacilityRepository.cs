using System.Xml.Linq;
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

    public async Task<Facility> DeleteFacility(string userId, Guid FacilityId)
    {
        var facility = await _appDbContext.Facilities.FindAsync(FacilityId);
        if (facility == null) return null;

        facility.IsActive = false;
        facility.UpdatedUser = Guid.Parse(userId);
        facility.UpdatedAt = DateTime.UtcNow;

        _appDbContext.Facilities.Update(facility);
        await _appDbContext.SaveChangesAsync();
        return facility;
    }

    public async Task<IEnumerable<Facility>> GetFacilities()
    {
        return await _appDbContext.Facilities.Where(facility => facility.IsActive == true).OrderByDescending(facility => facility.UpdatedAt).ToListAsync();
    }

    public async Task<Facility?> GetFacilityById(Guid FacilityId)
    {
        return await _appDbContext.Facilities.FindAsync(FacilityId);
    }

    public async Task<List<Facility>> GetFacilitiesByOrgId(Guid OrganizationId)
    {
        return await _appDbContext.Facilities.Where(f => f.OrganizationId == OrganizationId && f.IsActive == true).OrderByDescending(facility => facility.UpdatedAt).ToListAsync();
    }

    public async Task<Facility> UpdateFacility(Guid FacilityId, Facility updatedFacility)
    {
        var facility = await _appDbContext.Facilities.FindAsync(FacilityId);
        if (facility == null) return null;

        _appDbContext.Entry(facility).CurrentValues.SetValues(updatedFacility);

        await _appDbContext.SaveChangesAsync();
        return facility;
    }

    public async Task<List<Guid>> GetFacilityIdsByOrgId(Guid orgId)
    {
        return await _appDbContext.Facilities.Where(a => a.OrganizationId == orgId).Select(x => x.FacilityId).ToListAsync();
    }

    public async Task<Facility?> GetFacilityByName(string Name)
    {
        return await _appDbContext.Facilities.Where(f => f.IsActive == true).FirstOrDefaultAsync(f => f.Name == Name);
    }

    public async Task<Facility?> GetTargetFacility(Guid facilityId)
    {
        return await _appDbContext.Facilities.Where(f => f.IsActive == true).FirstOrDefaultAsync(f => f.FacilityId == facilityId);
    }

    public async Task<List<Facility>> DeleteFacilityByOrgId(Guid organizationId)
    {
        var facilities = await _appDbContext.Facilities.Where(f => f.OrganizationId == organizationId && f.IsActive == true).ToListAsync();

        if (!facilities.Any())
            return null;

        foreach(var facility in facilities)
        {
            facility.IsActive = false;
        }
        await _appDbContext.SaveChangesAsync();

        return facilities;

    }
}
