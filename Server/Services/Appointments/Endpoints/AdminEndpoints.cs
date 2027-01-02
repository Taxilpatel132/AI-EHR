using Appointments.Data;
using Appointments.Models;
using Microsoft.EntityFrameworkCore;

namespace Appointments.Endpoints;

public static class AdminEndpoints
{
    public record DoctorUpsertRequest(string DoctorName, string Specialization,
        string? Email, string? PhoneNumber, bool IsActive = true);
    public record AvailabilityWindowRequest(int[] Days, string StartTime, string EndTime,
        int SlotDurationMinutes, bool IsAvailable = true);
    public record RescheduleRequest(DateOnly AppointmentDate, string StartTime);

    public static void Map(WebApplication app)
    {
        var admin = app.MapGroup("/api/admin");

        // ===================== Dashboard stats =====================
        admin.MapGet("/stats", async (AppDbContext db) =>
        {
            var doctors = await db.Doctors.CountAsync();
            var total = await db.Appointments.CountAsync();
            var byStatus = await db.Appointments
                .GroupBy(a => a.Status)
                .Select(g => new { status = g.Key, count = g.Count() })
                .ToListAsync();

            return Results.Ok(new
            {
                totalDoctors = doctors,
                totalAppointments = total,
                pending = byStatus.FirstOrDefault(s => s.status == Appointment.StatusPending)?.count ?? 0,
                confirmed = byStatus.FirstOrDefault(s => s.status == Appointment.StatusConfirmed)?.count ?? 0,
                completed = byStatus.FirstOrDefault(s => s.status == Appointment.StatusCompleted)?.count ?? 0,
                cancelled = byStatus
                    .Where(s => s.status is Appointment.StatusCancelled or Appointment.StatusRejected)
                    .Sum(s => s.count)
            });
        });

        // ===================== Doctor CRUD =====================
        admin.MapGet("/doctors", async (AppDbContext db) =>
            await db.Doctors
                .OrderBy(d => d.DoctorName)
                .Select(d => new
                {
                    d.DoctorId, d.DoctorName, d.Specialization, d.Email, d.PhoneNumber, d.IsActive,
                    availabilityCount = db.DoctorAvailabilities.Count(a => a.DoctorId == d.DoctorId && a.IsAvailable)
                })
                .ToListAsync());

        admin.MapPost("/doctors", async (DoctorUpsertRequest req, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(req.DoctorName) || string.IsNullOrWhiteSpace(req.Specialization))
                return Results.BadRequest(new { error = "DoctorName and Specialization are required." });

            var doctor = new Doctor
            {
                DoctorName = req.DoctorName.Trim(),
                Specialization = req.Specialization.Trim(),
                Email = req.Email?.Trim(),
                PhoneNumber = req.PhoneNumber?.Trim(),
                IsActive = req.IsActive
            };
            db.Doctors.Add(doctor);
            await db.SaveChangesAsync();
            return Results.Created($"/api/admin/doctors/{doctor.DoctorId}", doctor);
        });

        admin.MapPut("/doctors/{id:int}", async (int id, DoctorUpsertRequest req, AppDbContext db) =>
        {
            var doctor = await db.Doctors.FindAsync(id);
            if (doctor is null) return Results.NotFound(new { error = "Doctor not found." });

            doctor.DoctorName = string.IsNullOrWhiteSpace(req.DoctorName) ? doctor.DoctorName : req.DoctorName.Trim();
            doctor.Specialization = string.IsNullOrWhiteSpace(req.Specialization) ? doctor.Specialization : req.Specialization.Trim();
            doctor.Email = req.Email?.Trim();
            doctor.PhoneNumber = req.PhoneNumber?.Trim();
            doctor.IsActive = req.IsActive;
            await db.SaveChangesAsync();
            return Results.Ok(doctor);
        });

        admin.MapDelete("/doctors/{id:int}", async (int id, AppDbContext db) =>
        {
            var doctor = await db.Doctors.FindAsync(id);
            if (doctor is null) return Results.NotFound(new { error = "Doctor not found." });

            try
            {
                db.Doctors.Remove(doctor); // cascades to DoctorAvailability
                await db.SaveChangesAsync();
                return Results.NoContent();
            }
            catch (DbUpdateException)
            {
                return Results.Conflict(new
                {
                    error = "This doctor has appointments and cannot be deleted. Deactivate the doctor instead."
                });
            }
        });

        // ===================== Doctor availability =====================
        admin.MapGet("/doctors/{id:int}/availability", async (int id, AppDbContext db) =>
        {
            var rows = await db.DoctorAvailabilities
                .Where(a => a.DoctorId == id)
                .OrderBy(a => a.DayOfWeek).ThenBy(a => a.StartTime)
                .Select(a => new
                {
                    a.AvailabilityId, a.DayOfWeek, a.StartTime, a.EndTime,
                    a.SlotDurationMinutes, a.IsAvailable
                })
                .ToListAsync();
            return Results.Ok(rows);
        });

        // Replaces all availability windows for the given days.
        admin.MapPut("/doctors/{id:int}/availability", async (int id, AvailabilityWindowRequest req, AppDbContext db) =>
        {
            var doctor = await db.Doctors.FindAsync(id);
            if (doctor is null) return Results.NotFound(new { error = "Doctor not found." });

            if (req.Days is null || req.Days.Length == 0)
                return Results.BadRequest(new { error = "Select at least one day." });
            if (!TimeOnly.TryParse(req.StartTime, out var start) || !TimeOnly.TryParse(req.EndTime, out var end)
                || end <= start || req.SlotDurationMinutes <= 0)
                return Results.BadRequest(new { error = "Invalid time range or slot duration." });
            if (req.Days.Any(d => d is < 0 or > 6))
                return Results.BadRequest(new { error = "DayOfWeek must be 0 (Sunday) to 6 (Saturday)." });

            var existing = await db.DoctorAvailabilities
                .Where(a => a.DoctorId == id && req.Days.Contains(a.DayOfWeek))
                .ToListAsync();
            db.DoctorAvailabilities.RemoveRange(existing);

            foreach (var day in req.Days.Distinct())
            {
                db.DoctorAvailabilities.Add(new DoctorAvailability
                {
                    DoctorId = id,
                    DayOfWeek = (byte)day,
                    StartTime = start,
                    EndTime = end,
                    SlotDurationMinutes = req.SlotDurationMinutes,
                    IsAvailable = req.IsAvailable
                });
            }

            await db.SaveChangesAsync();
            return Results.Ok(new { message = "Availability updated." });
        });

        // ===================== Appointment management =====================
        admin.MapGet("/appointments", async (DateOnly? date, int? doctorId, string? status, AppDbContext db) =>
        {
            var query = db.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .AsQueryable();

            if (date.HasValue) query = query.Where(a => a.AppointmentDate == date.Value);
            if (doctorId.HasValue) query = query.Where(a => a.DoctorId == doctorId.Value);
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(a => a.Status == status);

            var items = await query
                .OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime)
                .Select(a => new
                {
                    a.AppointmentId,
                    a.PatientId,
                    patientName = a.Patient != null ? a.Patient.FullName : null,
                    patientPhone = a.Patient != null ? a.Patient.PhoneNumber : null,
                    a.DoctorId,
                    doctorName = a.Doctor != null ? a.Doctor.DoctorName : null,
                    doctorSpecialization = a.Doctor != null ? a.Doctor.Specialization : null,
                    a.AppointmentDate,
                    a.StartTime,
                    a.EndTime,
                    a.ReasonForVisit,
                    a.Status,
                    a.CreatedAt
                })
                .ToListAsync();

            return Results.Ok(items);
        });

        admin.MapGet("/appointments/{id:int}", async (int id, AppDbContext db) =>
        {
            var a = await db.Appointments
                .Include(x => x.Patient).Include(x => x.Doctor)
                .FirstOrDefaultAsync(x => x.AppointmentId == id);
            if (a is null) return Results.NotFound(new { error = "Appointment not found." });
            return Results.Ok(a);
        });

        // Status transitions
        admin.MapPost("/appointments/{id:int}/approve", (int id, AppDbContext db) =>
            SetStatus(id, Appointment.StatusPending, Appointment.StatusConfirmed, db));
        admin.MapPost("/appointments/{id:int}/reject", (int id, AppDbContext db) =>
            SetStatus(id, Appointment.StatusPending, Appointment.StatusRejected, db));
        admin.MapPost("/appointments/{id:int}/complete", (int id, AppDbContext db) =>
            SetStatus(id, Appointment.StatusConfirmed, Appointment.StatusCompleted, db));
        admin.MapPost("/appointments/{id:int}/cancel", (int id, AppDbContext db) =>
            SetStatus(id, null, Appointment.StatusCancelled, db));

        // Reschedule: move to a new date/time, re-validated against availability
        admin.MapPost("/appointments/{id:int}/reschedule", async (int id, RescheduleRequest req, AppDbContext db) =>
        {
            var a = await db.Appointments.FindAsync(id);
            if (a is null) return Results.NotFound(new { error = "Appointment not found." });
            if (a.Status is Appointment.StatusCancelled or Appointment.StatusRejected or Appointment.StatusCompleted)
                return Results.BadRequest(new { error = "Only pending or confirmed appointments can be rescheduled." });

            if (!TimeOnly.TryParse(req.StartTime, out var startTime))
                return Results.BadRequest(new { error = "Invalid StartTime. Use HH:mm." });

            var dayOfWeek = (byte)req.AppointmentDate.DayOfWeek;
            var window = await db.DoctorAvailabilities
                .Where(x => x.DoctorId == a.DoctorId && x.DayOfWeek == dayOfWeek
                            && x.IsAvailable && x.StartTime <= startTime)
                .OrderBy(x => x.StartTime)
                .FirstOrDefaultAsync();

            if (window is null)
                return Results.BadRequest(new { error = "Doctor is not available on the selected date." });

            var endTime = startTime.AddMinutes(window.SlotDurationMinutes);
            if (endTime > window.EndTime)
                return Results.BadRequest(new { error = "Selected time is outside the doctor's availability window." });

            var overlaps = await db.Appointments.AnyAsync(x =>
                x.AppointmentId != id
                && x.DoctorId == a.DoctorId
                && x.AppointmentDate == req.AppointmentDate
                && Appointment.ActiveStatuses.Contains(x.Status)
                && x.StartTime < endTime
                && x.EndTime > startTime);

            if (overlaps)
                return Results.Conflict(new { error = "The requested slot overlaps an existing appointment." });

            a.AppointmentDate = req.AppointmentDate;
            a.StartTime = startTime;
            a.EndTime = endTime;
            await db.SaveChangesAsync();

            return Results.Ok(new { a.AppointmentId, a.AppointmentDate, a.StartTime, a.EndTime, a.Status });
        });
    }

    private static async Task<IResult> SetStatus(int id, string? allowedFrom, string newStatus, AppDbContext db)
    {
        var a = await db.Appointments.FindAsync(id);
        if (a is null) return Results.NotFound(new { error = "Appointment not found." });
        if (allowedFrom is not null && a.Status != allowedFrom)
            return Results.BadRequest(new { error = $"Cannot transition from '{a.Status}' to '{newStatus}'." });
        if (a.Status == newStatus)
            return Results.Ok(new { a.AppointmentId, a.Status, message = "Already in that state." });

        a.Status = newStatus;
        await db.SaveChangesAsync();
        return Results.Ok(new { a.AppointmentId, a.Status });
    }
}
