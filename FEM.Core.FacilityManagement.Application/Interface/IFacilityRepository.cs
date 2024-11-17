using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEM.Core.FacilityManagement.Application.DTO;
using FEM.Core.FacilityManagement.Domain.Models;

namespace FEM.Core.FacilityManagement.Application.Interface
{
    internal interface IFacilityRepository
    {

        Task<IEnumerable<Facility>> GetFacilities();

        Task<Facility> GetFacilityById(Guid FacilityId);

        Task<IEnumerable<Facility>> CreateFacility(RequestFacilityDTO requestFacilityDTO);

        Task<IEnumerable<Facility>> UpdateFacility(Guid FacilityId, RequestFacilityDTO requestFacilityDTO);

        Task<IEnumerable<Facility>> DeleteFacility(Guid FacilityId);

    }
}
