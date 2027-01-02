namespace Appointments.Models;

public class Appointment
{
    public const string StatusPending = "Pending";
    public const string StatusConfirmed = "Confirmed";
    public const string StatusRejected = "Rejected";
    public const string StatusCompleted = "Completed";
    public const string StatusCancelled = "Cancelled";

    public static readonly string[] ActiveStatuses = [StatusPending, StatusConfirmed];

    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? ReasonForVisit { get; set; }
    public string Status { get; set; } = StatusConfirmed;
    public DateTime CreatedAt { get; set; }
}
