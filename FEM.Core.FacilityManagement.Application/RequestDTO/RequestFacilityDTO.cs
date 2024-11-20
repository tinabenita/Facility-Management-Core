using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEM.Core.FacilityManagement.Application.DTO;

public class RequestFacilityDTO
{


    [Required]
    [MinLength(1), MaxLength(30)]
    public string Name { get; set; } = string.Empty;


    [Required]
    [MinLength(3), MaxLength(30)]
    public string StreetAddress { get; set; } = string.Empty;

    [Required]
    [MinLength(3), MaxLength(30)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MinLength(3), MaxLength(30)]
    public string Country { get; set; } = string.Empty;


    [Required]
    [RegularExpression(@"^[a-zA-Z0-9]{3,6}$", ErrorMessage = "Please enter a valid Postal Code")]
    public string PinCode { get; set; } = string.Empty;


    [Required]
    public Guid OrganizationId { get; set; }

}
