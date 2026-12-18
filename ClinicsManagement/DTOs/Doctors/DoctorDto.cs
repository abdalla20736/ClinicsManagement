using ClinicsManagement.Entities.Enums;

namespace ClinicsManagement.DTOs.Clinics;

public class DoctorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public Title Title { get; set; }
    public int YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
    public string ClinicName { get; set; } = default!;
}
