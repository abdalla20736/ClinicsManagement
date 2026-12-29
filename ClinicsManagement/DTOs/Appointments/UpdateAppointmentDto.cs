using ClinicsManagement.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace ClinicsManagement.DTOs.Appointments;

public class UpdateAppointmentDto
{
    [Required(ErrorMessage = "Please select a patient.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid patient.")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Please select a doctor.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid doctor.")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Please select an appointment date.")]
    public DateTime AppointmentDate { get; set; }

    [Required(ErrorMessage = "Please enter the appointment start time.")]
    public TimeSpan StartTime { get; set; }

    [Required(ErrorMessage = "Please enter the appointment end time.")]
    public TimeSpan EndTime { get; set; }

    [EnumDataType(typeof(AppointmentStatus), ErrorMessage = "Please select a valid appointment status.")]
    public AppointmentStatus Status { get; set; }

    [MaxLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
    public string? Notes { get; set; }
}
