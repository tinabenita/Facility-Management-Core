using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEM.Core.FacilityManagement.Application.ResponseDTO
{
    public class ResponseFacilityDTO
    {
        [Required]
        public Guid FacilityId { get; set; }


        [Required]
        [MinLength(1), MaxLength(30)]
        public string Name { get; set; } = string.Empty;


        [Required]
        [MinLength(3), MaxLength(30)]
        public string StreetAddress { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;


        [Required]
        [RegularExpression(@"^[a-zA-Z0-9]{3,6}$", ErrorMessage = "Please enter a valid Pin Code")]
        public string PinCode { get; set; } = string.Empty;

        [Required]
        public Guid OrganizationId { get; set; }

        [Required]
        public decimal TargetA { get; set; }

        [Required]
        public decimal TargetB { get; set; }

    }
}
