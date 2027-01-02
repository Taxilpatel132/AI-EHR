using Appointments.Models;
using Microsoft.EntityFrameworkCore;

namespace Appointments.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorAvailability> DoctorAvailabilities => Set<DoctorAvailability>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>(e =>
        {
            e.ToTable("Doctors");
            e.HasKey(d => d.DoctorId);
            e.Property(d => d.DoctorId).ValueGeneratedOnAdd();
            e.Property(d => d.DoctorName).HasMaxLength(200).IsRequired();
            e.Property(d => d.Specialization).HasMaxLength(200).IsRequired();
            e.Property(d => d.Email).HasMaxLength(200);
            e.Property(d => d.PhoneNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<DoctorAvailability>(e =>
        {
            e.ToTable("DoctorAvailability");
            e.HasKey(a => a.AvailabilityId);
            e.Property(a => a.AvailabilityId).ValueGeneratedOnAdd();
            e.Property(a => a.DayOfWeek).HasColumnType("tinyint");
            e.HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Patient>(e =>
        {
            e.ToTable("Patients");
            e.HasKey(p => p.PatientId);
            e.Property(p => p.PatientId).ValueGeneratedOnAdd();
            e.Property(p => p.FullName).HasMaxLength(200).IsRequired();
            e.Property(p => p.Gender).HasMaxLength(20).IsRequired();
            e.Property(p => p.PhoneNumber).HasMaxLength(50).IsRequired();
            e.Property(p => p.Email).HasMaxLength(200);
            e.Property(p => p.CreatedAt).HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Appointment>(e =>
        {
            e.ToTable("Appointments");
            e.HasKey(a => a.AppointmentId);
            e.Property(a => a.AppointmentId).ValueGeneratedOnAdd();
            e.Property(a => a.ReasonForVisit).HasMaxLength(500);
            e.Property(a => a.Status).HasMaxLength(20).IsRequired()
                .HasDefaultValue(Appointment.StatusPending);
            e.Property(a => a.CreatedAt).HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()")
                .ValueGeneratedOnAdd();
            e.HasOne(a => a.Patient)
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
