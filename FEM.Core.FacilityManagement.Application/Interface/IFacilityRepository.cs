using FEM.Core.FacilityManagement.Domain.Models;

namespace FEM.Core.FacilityManagement.Application.Interface
{
    public interface IFacilityRepository
    {

        Task<IEnumerable<Facility>> GetFacilities();

        Task<Facility> GetFacilityById(Guid facilityId);

        Task<List<Facility>> GetFacilitiesByOrgId(Guid organizationId);

        Task<Facility> CreateFacility(Facility facility);

        Task<Facility> UpdateFacility(Guid facilityId, Facility updatedFacility);

        Task<Facility> DeleteFacility(string userId, Guid facilityId);

        Task<List<Guid>> GetFacilityIdsByOrgId(Guid organizationId);

        Task<Facility> GetFacilityByName(string name);

        Task<Facility> GetTargetFacility(Guid facilityId);

        Task<List<string>> DeleteFacilityByOrgId(Guid organizationId);

    }
}
