using ClinicsManagement.Entities.Enums;

namespace ClinicsManagement.Entities;

public class Appointment : BaseEntity
{
    public int Id { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = default!;

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = default!;

    public DateTime AppointmentDate { get; set; }

    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public string? Notes { get; set; }
}
