using Appointments.Data;
using Appointments.Models;
using Microsoft.EntityFrameworkCore;

namespace Appointments.Endpoints;

public static class BookingEndpoints
{
    public record PatientRequest(string FullName, int Age, string Gender, string PhoneNumber, string? Email);
    public record AppointmentRequest(int PatientId, int DoctorId, DateOnly AppointmentDate,
        string StartTime, string? ReasonForVisit);

    public static void Map(WebApplication app)
    {
        app.MapGet("/", () => Results.Ok(new
        {
            service = "AI-EHR Appointments API",
            health = "/api/health/db",
            docs = "/openapi/v1.json"
        }));

        // --- Health / connection verification ---
        app.MapGet("/api/health/db", async (AppDbContext db) =>
        {
            try
            {
                var conn = db.Database.GetDbConnection();
                await conn.OpenAsync();
                await using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT @@SERVERNAME, DB_NAME(), SYSUTCDATETIME()";
                await using var reader = await cmd.ExecuteReaderAsync();
                await reader.ReadAsync();
                return Results.Ok(new
                {
                    status = "connected",
                    server = reader.GetString(0),
                    database = reader.GetString(1),
                    serverTimeUtc = reader.GetDateTime(2)
                });
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    title: "Database connection failed",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        });

        // --- Doctors (public list for booking) ---
        app.MapGet("/api/doctors", async (AppDbContext db) =>
            await db.Doctors
                .Where(d => d.IsActive)
                .OrderBy(d => d.DoctorName)
                .Select(d => new
                {
                    d.DoctorId,
                    d.DoctorName,
                    d.Specialization,
                    d.Email,
                    d.PhoneNumber
                })
                .ToListAsync());

        // --- Slots for a doctor on a date (Pending + Confirmed block slots) ---
        app.MapGet("/api/doctors/{doctorId:int}/slots", async (int doctorId, DateOnly date, AppDbContext db) =>
        {
            var doctor = await db.Doctors.FirstOrDefaultAsync(d => d.DoctorId == doctorId && d.IsActive);
            if (doctor is null)
                return Results.NotFound(new { error = "Doctor not found or inactive." });

            var dayOfWeek = (byte)date.DayOfWeek;

            var windows = await db.DoctorAvailabilities
                .Where(a => a.DoctorId == doctorId && a.DayOfWeek == dayOfWeek && a.IsAvailable)
                .ToListAsync();

            var booked = await db.Appointments
                .Where(a => a.DoctorId == doctorId
                            && a.AppointmentDate == date
                            && Appointment.ActiveStatuses.Contains(a.Status))
                .Select(a => new { a.StartTime, a.EndTime })
                .ToListAsync();

            var slots = new List<object>();
            foreach (var w in windows)
            {
                for (var t = w.StartTime; t.AddMinutes(w.SlotDurationMinutes) <= w.EndTime;
                     t = t.AddMinutes(w.SlotDurationMinutes))
                {
                    var end = t.AddMinutes(w.SlotDurationMinutes);
                    var isBooked = booked.Any(b => t < b.EndTime && end > b.StartTime);
                    slots.Add(new
                    {
                        startTime = t.ToString("HH:mm"),
                        endTime = end.ToString("HH:mm"),
                        durationMinutes = w.SlotDurationMinutes,
                        isAvailable = !isBooked
                    });
                }
            }

            return Results.Ok(new
            {
                doctorId,
                doctorName = doctor.DoctorName,
                doctorSpecialization = doctor.Specialization,
                date = date.ToString("yyyy-MM-dd"),
                dayOfWeek = date.DayOfWeek.ToString(),
                slots = slots.OrderBy(s => ((dynamic)s).startTime)
            });
        });

        // --- Create patient (walk-up / legacy) ---
        app.MapPost("/api/patients", async (PatientRequest request, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(request.FullName) || request.Age is < 0 or > 130
                || string.IsNullOrWhiteSpace(request.PhoneNumber))
                return Results.BadRequest(new { error = "FullName, valid Age and PhoneNumber are required." });

            var patient = new Patient
            {
                FullName = request.FullName.Trim(),
                Age = request.Age,
                Gender = string.IsNullOrWhiteSpace(request.Gender) ? "Unknown" : request.Gender.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim()
            };

            db.Patients.Add(patient);
            await db.SaveChangesAsync();

            return Results.Created($"/api/patients/{patient.PatientId}", new
            {
                patient.PatientId,
                patient.FullName,
                patient.Age,
                patient.Gender,
                patient.PhoneNumber,
                patient.Email
            });
        });

        app.MapGet("/api/patients/demo", async (AppDbContext db) =>
        {
            const string phoneNumber = "+10000000001";
            var patient = await db.Patients.FirstOrDefaultAsync(p => p.PhoneNumber == phoneNumber);
            if (patient is null)
            {
                patient = new Patient
                {
                    FullName = "Preya",
                    Age = 30,
                    Gender = "Female",
                    PhoneNumber = phoneNumber,
                    Email = null
                };
                db.Patients.Add(patient);
                await db.SaveChangesAsync();
            }

            return Results.Ok(new
            {
                patient.PatientId,
                patient.FullName,
                patient.Age,
                patient.Gender,
                patient.PhoneNumber,
                patient.Email,
                patientCode = "P001"
            });
        });

        // --- Book appointment (status = Pending until admin approves) ---
        app.MapPost("/api/appointments", async (AppointmentRequest request, AppDbContext db) =>
        {
            var doctor = await db.Doctors.FirstOrDefaultAsync(d => d.DoctorId == request.DoctorId && d.IsActive);
            if (doctor is null)
                return Results.BadRequest(new { error = "Doctor not found or inactive." });

            var patient = await db.Patients.FindAsync(request.PatientId);
            if (patient is null)
                return Results.BadRequest(new { error = "Patient not found." });

            if (!TimeOnly.TryParse(request.StartTime, out var startTime))
                return Results.BadRequest(new { error = "Invalid StartTime. Use HH:mm." });

            var dayOfWeek = (byte)request.AppointmentDate.DayOfWeek;

            var window = await db.DoctorAvailabilities
                .Where(a => a.DoctorId == request.DoctorId
                            && a.DayOfWeek == dayOfWeek
                            && a.IsAvailable
                            && a.StartTime <= startTime)
                .OrderBy(a => a.StartTime)
                .FirstOrDefaultAsync();

            if (window is null)
                return Results.BadRequest(new { error = "No availability window for this doctor on the selected date." });

            var endTime = startTime.AddMinutes(window.SlotDurationMinutes);
            if (endTime > window.EndTime)
                return Results.BadRequest(new { error = "Selected time is outside the doctor's availability window." });

            var slotOffsetMinutes = (int)(startTime - window.StartTime).TotalMinutes;
            if (slotOffsetMinutes % window.SlotDurationMinutes != 0)
                return Results.BadRequest(new { error = "Selected time does not align with the slot duration." });

            var overlaps = await db.Appointments.AnyAsync(a =>
                a.DoctorId == request.DoctorId
                && a.AppointmentDate == request.AppointmentDate
                && Appointment.ActiveStatuses.Contains(a.Status)
                && a.StartTime < endTime
                && a.EndTime > startTime);

            if (overlaps)
                return Results.Conflict(new { error = "This slot is already booked. Please choose another slot." });

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = request.AppointmentDate,
                StartTime = startTime,
                EndTime = endTime,
                ReasonForVisit = request.ReasonForVisit,
                Status = Appointment.StatusPending
            };

            db.Appointments.Add(appointment);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
            {
                // UX_Appointments_ActiveSlot prevents double booking at the database level.
                return Results.Conflict(new { error = "This slot was just booked by someone else. Please choose another slot." });
            }

            return Results.Created($"/api/appointments/{appointment.AppointmentId}", new
            {
                appointment.AppointmentId,
                appointment.PatientId,
                appointment.DoctorId,
                appointment.AppointmentDate,
                appointment.StartTime,
                appointment.EndTime,
                appointment.ReasonForVisit,
                appointment.Status
            });
        });

        // --- Patient's own appointments ---
        app.MapGet("/api/patients/{patientId:int}/appointments", async (int patientId, AppDbContext db) =>
        {
            var items = await db.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.StartTime)
                .Select(a => new
                {
                    a.AppointmentId,
                    a.PatientId,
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
    }
}
