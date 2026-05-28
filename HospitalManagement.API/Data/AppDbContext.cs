using HospitalManagement.API.Models;
using HospitalManagement.API.Models.Identity;
using HospitalManagement.API.Repository.Implementations;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace HospitalManagement.API.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }


        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Secretary> Secretaries { get; set; }
        public DbSet<Bed> Beds { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<PatientAdmission> PatientAdmissions { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
        public DbSet<MedicineCategory> MedicineCategories { get; set; }
        public DbSet<PharmacyDispense> PharmacyDispenses { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceItem> InvoiceItems { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<NurseSchedule> NurseSchedules { get; set; }







        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // =====================
            // Invoice Relationships
            // =====================

            builder.Entity<Invoice>()
                .HasOne(i => i.Patient)
                .WithMany()
                .HasForeignKey(i => i.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Invoice>()
                .HasOne(i => i.Appointment)
                .WithMany()
                .HasForeignKey(i => i.AppointmentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Invoice>()
                .HasOne(i => i.Admission)
                .WithMany()
                .HasForeignKey(i => i.AdmissionId)
                .OnDelete(DeleteBehavior.NoAction);

            // =====================
            // Decimal Precision Fix
            // =====================

            builder.Entity<Invoice>()
                .Property(i => i.TotalAmount)
                .HasPrecision(18, 2);

            builder.Entity<InvoiceItem>()
                .Property(i => i.Amount)
                .HasPrecision(18, 2);

            // ── علاقة InvoiceItem مع Invoice ─────────────────
            // Cascade: لو الفاتورة اتمسحت، البنود بتتمسح معاها
            builder.Entity<InvoiceItem>()
                .HasOne(item => item.Invoice)
                .WithMany(i => i.Items)
                .HasForeignKey(item => item.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<Doctor>()
              .Property(d => d.ConsultationFee)
              .HasPrecision(18, 2);

            // Secretary → ApplicationUser (One-to-One)
            builder.Entity<Secretary>()
                .HasOne(s => s.User)
                .WithOne(u => u.Secretary)
                .HasForeignKey<Secretary>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            //  Secretary → Doctor (Many-to-One)
            builder.Entity<Secretary>()
                .HasOne(s => s.AssignedDoctor)
                .WithMany()
                .HasForeignKey(s => s.AssignedDoctorId)
                .OnDelete(DeleteBehavior.SetNull);

            //  Appointment → Secretary (Many-to-One)
            builder.Entity<Appointment>()
                .HasOne(a => a.Secretary)
                .WithMany()
                .HasForeignKey(a => a.SecretaryId)
                .OnDelete(DeleteBehavior.SetNull);


            builder.Entity<MedicalRecord>()
    .HasOne(m => m.Patient)
    .WithMany()
    .HasForeignKey(m => m.PatientId)
    .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MedicalRecord>()
                .HasOne(m => m.Doctor)
                .WithMany()
                .HasForeignKey(m => m.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MedicalRecord>()
                .HasOne(m => m.Appointment)
                .WithMany()
                .HasForeignKey(m => m.AppointmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── علاقات Prescription ───────────────────────────
            // Cascade: لو MedicalRecord اتمسح، الـ Prescriptions بتاعته بتتمسح
            builder.Entity<Prescription>()
                .HasOne(p => p.MedicalRecord)
                .WithMany(m => m.Prescriptions)
                .HasForeignKey(p => p.MedicalRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Prescription>()
                .HasOne(p => p.Patient)
                .WithMany()
                .HasForeignKey(p => p.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Prescription>()
                .HasOne(p => p.Doctor)
                .WithMany()
                .HasForeignKey(p => p.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── علاقات PrescriptionItem ───────────────────────
            // Cascade: لو الوصفة اتمسحت، الأدوية بتاعتها بتتمسح
            builder.Entity<PrescriptionItem>()
                .HasOne(i => i.Prescription)
                .WithMany(p => p.Items)
                .HasForeignKey(i => i.PrescriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PrescriptionItem>()
                .HasOne(i => i.Medicine)
                .WithMany(m => m.PrescriptionItems)
                .HasForeignKey(i => i.MedicineId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Medicine>()
    .HasOne(m => m.Category)
    .WithMany(c => c.Medicines)
    .HasForeignKey(m => m.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);

            // ── تنسيق الـ decimal لـ Medicine ───────────────
            builder.Entity<Medicine>()
                .Property(m => m.Price)
                .HasColumnType("decimal(10,2)");

            // ── علاقة PharmacyDispense مع Prescription ───────
              builder.Entity<Medicine>()
            .HasOne(m => m.Category)
            .WithMany(c => c.Medicines)
           .HasForeignKey(m => m.CategoryId)
           .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Medicine>()
                .Property(m => m.Price)
                .HasColumnType("decimal(10,2)");

            builder.Entity<PharmacyDispense>()
                .HasOne(d => d.Prescription)
                .WithMany()
                .HasForeignKey(d => d.PrescriptionId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── علاقة PharmacyDispense مع Prescription ───────
            builder.Entity<PharmacyDispense>()
                .HasOne(d => d.Prescription)
                .WithMany()
                .HasForeignKey(d => d.PrescriptionId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<DoctorSchedule>()
    .HasOne(s => s.Doctor)
    .WithMany()
    .HasForeignKey(s => s.DoctorId)
    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DoctorSchedule>()
                .HasOne(s => s.Shift)
                .WithMany(sh => sh.DoctorSchedules)
                .HasForeignKey(s => s.ShiftId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── علاقات NurseSchedule ─────────────────────────
            builder.Entity<NurseSchedule>()
                .HasOne(s => s.Room)
                .WithMany()
                .HasForeignKey(s => s.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<NurseSchedule>()
                .HasOne(s => s.Shift)
                .WithMany(sh => sh.NurseSchedules)
                .HasForeignKey(s => s.ShiftId)
                .OnDelete(DeleteBehavior.Restrict);





        }
    }
}
