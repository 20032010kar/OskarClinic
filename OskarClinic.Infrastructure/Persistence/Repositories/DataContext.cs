using Microsoft.EntityFrameworkCore;
using OskarClinic.Domain.Entities;

namespace OskarClinic.Infrastructure.Persistence;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<HospitalAdmission> HospitalAdmissions => Set<HospitalAdmission>();
    public DbSet<Procedure> Procedures => Set<Procedure>();
    public DbSet<TreatmentRoom> TreatmentRooms => Set<TreatmentRoom>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.Property(u => u.FullName).HasMaxLength(200).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Pet>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Species).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Breed).HasMaxLength(100).IsRequired();

            entity.HasOne(p => p.Owner)
                .WithMany()
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TreatmentRoom>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.RoomNumber).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.DoctorName).HasMaxLength(150).IsRequired();
            entity.Property(a => a.Reason).HasMaxLength(500).IsRequired();
            entity.Property(a => a.Diagnosis).HasMaxLength(1000);

            entity.HasOne(a => a.Pet)
                .WithMany()
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HospitalAdmission>(entity =>
        {
            entity.HasKey(h => h.Id);
            entity.Property(h => h.Reason).HasMaxLength(500).IsRequired();

            entity.HasOne(h => h.Pet)
                .WithMany()
                .HasForeignKey(h => h.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.TreatmentRoom)
                .WithMany()
                .HasForeignKey(h => h.TreatmentRoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Procedure>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Title).HasMaxLength(200).IsRequired();

            entity.HasOne(p => p.Pet)
                .WithMany()
                .HasForeignKey(p => p.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Admission)
                .WithMany()
                .HasForeignKey(p => p.AdmissionId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(p => p.Appointment)
                .WithMany()
                .HasForeignKey(p => p.AppointmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}