using ClinicsManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicsManagement.DTOs.Patients;

public class CreatePatientDto
{
    [Required(ErrorMessage = "Please enter a full name.")]
    [MaxLength(100, ErrorMessage = "Please enter a full name with a maximum length of 100 characters.")]
    public string FullName { get; set; } = default!;
    [Required(ErrorMessage = "Please enter an email address.")]
    [MaxLength(100, ErrorMessage = "Please enter an email address with a maximum length of 100 characters.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = default!;
    [Required(ErrorMessage = "Please enter a phone number.")]
    [MaxLength(20, ErrorMessage = "Please enter a phone number with a maximum length of 20 characters.")]
    [RegularExpression(@"^(?:(?:\+?20)|0)?1[0125][0-9]{8}$", ErrorMessage = "Please enter a valid Egyptian mobile number.")]
    public string Phone { get; set; } = default!;
    [Required(ErrorMessage = "Please select a valid title.")]
    [MaxLength(20, ErrorMessage = "Please select a valid title with a maximum length of 50 characters.")]
    [EnumDataType(typeof(Title), ErrorMessage = "Please select a valid title.")]
    public Title Title { get; set; }
    [Required(ErrorMessage = "Please enter years of experience.")]
    public int YearsOfExperience { get; set; }
    [Required(ErrorMessage = "Please select a clinic.")]
    public int ClinicId { get; set; }
}
