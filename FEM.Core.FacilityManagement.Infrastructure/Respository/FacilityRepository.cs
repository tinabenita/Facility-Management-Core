using System.Xml.Linq;
using FEM.Core.FacilityManagement.Application.Extensions;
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
        if(await _appDbContext.Facilities.AnyAsync(f => (f.OrganizationId == facility.OrganizationId && f.Name.ToLower() == facility.Name.ToLower()) && f.IsActive == true))
            throw new ConflictException("Organization already exists in this facility");

        await _appDbContext.Facilities.AddAsync(facility);

        await _appDbContext.SaveChangesAsync();

        return facility;

    }

    public async Task<Facility> DeleteFacility(string userId, Guid facilityId)
    {
        var facility = await _appDbContext.Facilities.FindAsync(facilityId);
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

    public async Task<Facility?> GetFacilityById(Guid facilityId)
    {
        return await _appDbContext.Facilities.FindAsync(facilityId);
    }

    public async Task<List<Facility>> GetFacilitiesByOrgId(Guid organizationId)
    {
        return await _appDbContext.Facilities.Where(f => f.OrganizationId == organizationId && f.IsActive == true).OrderByDescending(facility => facility.UpdatedAt).ToListAsync();
    }

    public async Task<Facility> UpdateFacility(Guid facilityId, Facility updatedFacility)
    {
        if (await _appDbContext.Facilities.AnyAsync(f => (f.OrganizationId == updatedFacility.OrganizationId && f.Name.ToLower() == updatedFacility.Name.ToLower()) && f.IsActive == true && f.FacilityId != updatedFacility.FacilityId))
            throw new ConflictException("Organization already exists in this facility");

        var facility = await _appDbContext.Facilities.FindAsync(facilityId);
        if (facility == null) return null;


        _appDbContext.Entry(facility).CurrentValues.SetValues(updatedFacility);

        await _appDbContext.SaveChangesAsync();
        return facility;
    }

    public async Task<List<Guid>> GetFacilityIdsByOrgId(Guid organizationId)
    {
        return await _appDbContext.Facilities.Where(a => a.OrganizationId == organizationId).Select(x => x.FacilityId).ToListAsync();
    }

    public async Task<Facility?> GetTargetFacility(Guid facilityId)
    {
        return await _appDbContext.Facilities.Where(f => f.IsActive == true).FirstOrDefaultAsync(f => f.FacilityId == facilityId);
    }

    public async Task<List<string>> DeleteFacilityByOrgId(Guid organizationId)
    {
        using var transaction = await _appDbContext.Database.BeginTransactionAsync();

        List<string> facilityIds = await _appDbContext.Facilities.Where(f => f.OrganizationId == organizationId && f.IsActive == true).Select(f => f.FacilityId.ToString()).ToListAsync();

        await _appDbContext.Facilities
            .Where(f => f.OrganizationId == organizationId && f.IsActive == true)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.IsActive, false));

        await transaction.CommitAsync();

        return facilityIds;
    }
}
