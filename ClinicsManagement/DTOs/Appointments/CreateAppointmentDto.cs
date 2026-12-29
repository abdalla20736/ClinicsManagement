using System.ComponentModel.DataAnnotations;

namespace ClinicsManagement.DTOs.Appointments;

public class CreateAppointmentDto
{
    [Required(ErrorMessage = "Please select a patient.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid patient.")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Please select a doctor.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid doctor.")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Please select an appointment date.")]
    [Range(typeof(DateTime), "2026-12-29", "9999-12-31", ErrorMessage = "Appointment date must be valid.")]
    public DateTime AppointmentDate { get; set; }

    [Required(ErrorMessage = "Please enter the appointment start time.")]
    public TimeSpan StartTime { get; set; }

    [Required(ErrorMessage = "Please enter the appointment end time.")]
    public TimeSpan EndTime { get; set; }

    [MaxLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
    public string? Notes { get; set; }
}
