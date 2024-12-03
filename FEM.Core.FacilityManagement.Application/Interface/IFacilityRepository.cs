using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Application.ResponseDTO;
using FEM.Core.FacilityManagement.Domain.Models;

namespace FEM.Core.FacilityManagement.Application.Interface
{
    public interface IFacilityRepository
    {

        Task<IEnumerable<Facility>> GetFacilities();

        Task<Facility> GetFacilityById(Guid FacilityId);

        Task<List<Facility>> GetFacilitiesByOrgId(Guid OrganizationId);

        Task<Facility> CreateFacility(Facility facility);

        Task<Facility> UpdateFacility(Guid FacilityId, Facility updatedFacility);

        Task<bool> DeleteFacility(Guid FacilityId);

    }
}
