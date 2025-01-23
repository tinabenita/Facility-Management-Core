using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEM.Core.FacilityManagement.Application.ResponseDTO
{
    public class ResponseDeleteByOrg
    {
        [Required]
        public Guid FacilityId { get; set; }

        [Required]
        [MinLength(1), MaxLength(30)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public Guid OrganizationId { get; set; }
    }
}
