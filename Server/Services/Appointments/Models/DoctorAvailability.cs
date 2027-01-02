namespace Appointments.Models;

public class DoctorAvailability
{
    public int AvailabilityId { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public byte DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int SlotDurationMinutes { get; set; }
    public bool IsAvailable { get; set; }
}
