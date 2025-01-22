using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEM.Core.FacilityManagement.Application.ResponseDTO
{
    public class ResponeTargetDto
    {
        [Required]
        public Guid FacilityId { get; set; }

        [Required]
        public decimal TargetA { get; set; }

        [Required]
        public decimal TargetB { get; set; }
    }
}
