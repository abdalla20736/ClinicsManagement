using ClinicsManagement.Entities.Enums;

namespace ClinicsManagement.Entities;

public class Patient : BaseEntity
{
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string? Email { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = [];

}
