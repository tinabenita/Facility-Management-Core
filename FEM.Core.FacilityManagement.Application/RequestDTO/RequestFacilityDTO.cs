using System.ComponentModel.DataAnnotations;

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
    [MinLength(2), MaxLength(30)]
    public string Country { get; set; } = string.Empty;


    [Required]
    [RegularExpression(@"^[a-zA-Z0-9]{3,6}$", ErrorMessage = "Please enter a valid Postal Code")]
    public string PinCode { get; set; } = string.Empty;

    [Required]
    public Guid OrganizationId { get; set; }


    [Required]
    [Range(1,10000000)]
    public decimal TargetA { get; set; }

    [Required]
    [Range(1,10000000)]
    public decimal TargetB { get; set; }

}
