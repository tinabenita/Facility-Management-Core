using System.ComponentModel.DataAnnotations;

namespace FEM.Core.FacilityManagement.Application.DTO;

public class RequestFacilityDTO
{

    [Required]
    [RegularExpression(@"^[a-zA-Z0-9\s\*\(\)][a-zA-Z0-9\s&\-\.',!@#$%\(\)\*]{0,48}[a-zA-Z0-9\*!.]$", ErrorMessage = "Invalid facility name")]
    public string Name { get; set; } = string.Empty;


    [Required]
    [MinLength(3), MaxLength(30)]
    public string StreetAddress { get; set; } = string.Empty;

    [Required]
    public string City { get; set; } = string.Empty;

    [Required]
    public string Country { get; set; } = string.Empty;


    [Required]
    [RegularExpression(@"^(?=.*\d)(?!.*[ _-]{2})[a-zA-Z0-9_ -]{3,11}[a-zA-Z0-9]$", ErrorMessage = "Please enter a valid Postal Code")]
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
