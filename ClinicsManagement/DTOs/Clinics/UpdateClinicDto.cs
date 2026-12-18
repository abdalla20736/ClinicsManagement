using System.ComponentModel.DataAnnotations;

namespace ClinicsManagement.DTOs.Clinics;

public class UpdateClinicDto
{
    [Required]
    [MaxLength(100, ErrorMessage = "Please enter a name with a maximum length of 100 characters.")]
    public string Name { get; set; } = default!;
    [Required]
    [MaxLength(100, ErrorMessage = "Please enter a specialty with a maximum length of 100 characters.")]
    public string Specialty { get; set; } = default!;
    [Required]
    [MaxLength(200, ErrorMessage = "Please enter a location with a maximum length of 200 characters.")]
    public string Location { get; set; } = default!;
    [Required]
    [MaxLength(20, ErrorMessage = "Please enter a phone number with a maximum length of 20 characters.")]
    [RegularExpression(@"^(?:(?:\+?20)|0)?1[0125][0-9]{8}$", ErrorMessage = "Please enter a valid Egyptian mobile number.")]
    public string Phone { get; set; } = default!;
}
