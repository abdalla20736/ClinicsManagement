using ClinicsManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicsManagement.DTOs.Clinics;

public class AppointmentDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = default!;
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = default!;
    public DateTime AppointmentDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Notes { get; set; }

}
