using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;

namespace FinalProjectAPI.Models
{
    public class ClinicDbContext : IdentityDbContext<ApplicationUser>
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
            : base(options) { }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }

        // Override SaveChanges to handle UpdatedAt automatically
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                var entity = (BaseEntity)entityEntry.Entity;

                if (entityEntry.State == EntityState.Added)
                {
                    entity.CreatedAt = DateTime.UtcNow;
                    entity.UpdatedAt = null;
                }
                else
                {
                    entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            // Handle soft delete timestamps
            var deletedEntries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity &&
                           e.State == EntityState.Deleted);

            foreach (var entityEntry in deletedEntries)
            {
                var entity = (BaseEntity)entityEntry.Entity;

                entityEntry.State = EntityState.Modified;
                entity.IsDeleted = true;
                entity.DeletedAt = DateTime.UtcNow;
                entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // مهم جداً للـ Identity

            // Apply Global Query Filter for Soft Delete
            modelBuilder.Entity<Doctor>().HasQueryFilter(d => !d.IsDeleted);
            modelBuilder.Entity<Patient>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<Appointment>().HasQueryFilter(a => !a.IsDeleted);
            modelBuilder.Entity<MedicalRecord>().HasQueryFilter(m => !m.IsDeleted);

            // Configure Relationships between ApplicationUser and Doctor/Patient
            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.Patient)
                .WithOne(p => p.ApplicationUser)
                .HasForeignKey<Patient>(p => p.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.Doctor)
                .WithOne(d => d.ApplicationUser)
                .HasForeignKey<Doctor>(d => d.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure entity relationships and constraints
            ConfigureDoctor(modelBuilder.Entity<Doctor>());
            ConfigurePatient(modelBuilder.Entity<Patient>());
            ConfigureAppointment(modelBuilder.Entity<Appointment>());
            ConfigureMedicalRecord(modelBuilder.Entity<MedicalRecord>());

            // Seed Roles
            SeedRoles(modelBuilder);

            // Seed Data
            SeedData(modelBuilder);
        }

        private void ConfigureDoctor(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(d => d.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(d => d.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.Phone)
                .HasMaxLength(15);

            builder.Property(d => d.Specialization)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.LicenseNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(d => d.ConsultationFee)
                .HasColumnType("decimal(18,2)");

            builder.Property(d => d.WorkingHours)
                .HasMaxLength(100);

            // Unique Constraints with soft delete consideration
            builder.HasIndex(d => new { d.Email, d.IsDeleted })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            builder.HasIndex(d => new { d.LicenseNumber, d.IsDeleted })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            builder.HasIndex(d => new { d.Phone, d.IsDeleted })
                .IsUnique()
                .HasFilter("IsDeleted = 0");
        }

        private void ConfigurePatient(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Phone)
                .HasMaxLength(15);

            builder.Property(p => p.Gender)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(p => p.Address)
                .HasMaxLength(200);

            // Unique Constraints with soft delete consideration
            builder.HasIndex(p => new { p.Email, p.IsDeleted })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            builder.HasIndex(p => new { p.Phone, p.IsDeleted })
                .IsUnique()
                .HasFilter("IsDeleted = 0");

            // Index for better search performance
            builder.HasIndex(p => new { p.FirstName, p.LastName });
        }

        private void ConfigureAppointment(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(a => a.Id);

            // Relationships
            builder.HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.Status)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");

            builder.Property(a => a.Reason)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(a => a.Notes)
                .HasMaxLength(1000);

            // Indexes for better query performance
            builder.HasIndex(a => a.AppointmentDate);
            builder.HasIndex(a => a.Status);
            builder.HasIndex(a => new { a.PatientId, a.AppointmentDate });
            builder.HasIndex(a => new { a.DoctorId, a.AppointmentDate });

            // Check constraint for status values
            builder.HasCheckConstraint("CK_Appointment_Status",
                "[Status] IN ('Scheduled', 'Completed', 'Cancelled')");
        }

        private void ConfigureMedicalRecord(EntityTypeBuilder<MedicalRecord> builder)
        {
            builder.HasKey(m => m.Id);

            // Relationships
            builder.HasOne(m => m.Patient)
                .WithMany(p => p.MedicalRecords)
                .HasForeignKey(m => m.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.Doctor)
                .WithMany(d => d.MedicalRecords)
                .HasForeignKey(m => m.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(m => m.Diagnosis)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(m => m.Treatment)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(m => m.Prescription)
                .HasMaxLength(1000);

            // Indexes
            builder.HasIndex(m => m.PatientId);
            builder.HasIndex(m => m.DoctorId);
            builder.HasIndex(m => m.VisitDate);
        }

        // Method to include deleted entities (for admin purposes)
        public IQueryable<T> EntityWithDeleted<T>() where T : BaseEntity
        {
            return Set<T>().IgnoreQueryFilters();
        }

        // Soft Delete method
        public void SoftDelete<T>(T entity) where T : BaseEntity
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            Update(entity);
        }

        // Bulk Soft Delete method
        public void SoftDeleteRange<T>(IEnumerable<T> entities) where T : BaseEntity
        {
            foreach (var entity in entities)
            {
                entity.IsDeleted = true;
                entity.DeletedAt = DateTime.UtcNow;
                entity.UpdatedAt = DateTime.UtcNow;
            }
            UpdateRange(entities);
        }

        // Restore soft deleted entity
        public void Restore<T>(T entity) where T : BaseEntity
        {
            entity.IsDeleted = false;
            entity.DeletedAt = null;
            entity.UpdatedAt = DateTime.UtcNow;
            Update(entity);
        }

        // Bulk Restore method
        public void RestoreRange<T>(IEnumerable<T> entities) where T : BaseEntity
        {
            foreach (var entity in entities)
            {
                entity.IsDeleted = false;
                entity.DeletedAt = null;
                entity.UpdatedAt = DateTime.UtcNow;
            }
            UpdateRange(entities);
        }

        // Permanent delete (hard delete) - use with caution
        public void PermanentDelete<T>(T entity) where T : BaseEntity
        {
            Set<T>().Remove(entity);
        }

        private void SeedRoles(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "1",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new IdentityRole
                {
                    Id = "2",
                    Name = "Doctor",
                    NormalizedName = "DOCTOR",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                },
                new IdentityRole
                {
                    Id = "3",
                    Name = "Patient",
                    NormalizedName = "PATIENT",
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                }
            );
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var currentTime = DateTime.UtcNow;

            // Create Password Hasher
            var hasher = new PasswordHasher<ApplicationUser>();

         

            // Admin User
            var adminUser = new ApplicationUser
            {
                Id = "admin-user-id-001",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@clinic.com",
                NormalizedEmail = "ADMIN@CLINIC.COM",
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Administrator",
                Address = "Clinic Head Office",
                Gender = "Male",
                CreatedAt = currentTime,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123");

            // Doctor Users
            var doctorUser1 = new ApplicationUser
            {
                Id = "doctor-user-id-001",
                UserName = "dr.john",
                NormalizedUserName = "DR.JOHN",
                Email = "john.smith@clinic.com",
                NormalizedEmail = "JOHN.SMITH@CLINIC.COM",
                EmailConfirmed = true,
                PhoneNumber = "+201234567891",
                PhoneNumberConfirmed = true,
                FirstName = "John",
                LastName = "Smith",
                DateOfBirth = new DateTime(1980, 5, 15),
                Gender = "Male",
                Address = "Cairo, Egypt",
                CreatedAt = currentTime,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            doctorUser1.PasswordHash = hasher.HashPassword(doctorUser1, "Doctor@123");

            var doctorUser2 = new ApplicationUser
            {
                Id = "doctor-user-id-002",
                UserName = "dr.sarah",
                NormalizedUserName = "DR.SARAH",
                Email = "sarah.johnson@clinic.com",
                NormalizedEmail = "SARAH.JOHNSON@CLINIC.COM",
                EmailConfirmed = true,
                PhoneNumber = "+201234567892",
                PhoneNumberConfirmed = true,
                FirstName = "Sarah",
                LastName = "Johnson",
                DateOfBirth = new DateTime(1985, 8, 20),
                Gender = "Female",
                Address = "Alexandria, Egypt",
                CreatedAt = currentTime,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            doctorUser2.PasswordHash = hasher.HashPassword(doctorUser2, "Doctor@123");

            var doctorUser3 = new ApplicationUser
            {
                Id = "doctor-user-id-003",
                UserName = "dr.michael",
                NormalizedUserName = "DR.MICHAEL",
                Email = "michael.brown@clinic.com",
                NormalizedEmail = "MICHAEL.BROWN@CLINIC.COM",
                EmailConfirmed = true,
                PhoneNumber = "+201234567893",
                PhoneNumberConfirmed = true,
                FirstName = "Michael",
                LastName = "Brown",
                DateOfBirth = new DateTime(1978, 3, 10),
                Gender = "Male",
                Address = "Giza, Egypt",
                CreatedAt = currentTime,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            doctorUser3.PasswordHash = hasher.HashPassword(doctorUser3, "Doctor@123");

            // Patient Users
            var patientUser1 = new ApplicationUser
            {
                Id = "patient-user-id-001",
                UserName = "robert.wilson",
                NormalizedUserName = "ROBERT.WILSON",
                Email = "robert.wilson@email.com",
                NormalizedEmail = "ROBERT.WILSON@EMAIL.COM",
                EmailConfirmed = true,
                PhoneNumber = "+201234567894",
                PhoneNumberConfirmed = true,
                FirstName = "Robert",
                LastName = "Wilson",
                DateOfBirth = new DateTime(1985, 5, 15),
                Gender = "Male",
                Address = "123 Main Street, Cairo, Egypt",
                CreatedAt = currentTime,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            patientUser1.PasswordHash = hasher.HashPassword(patientUser1, "Patient@123");

            var patientUser2 = new ApplicationUser
            {
                Id = "patient-user-id-002",
                UserName = "emily.davis",
                NormalizedUserName = "EMILY.DAVIS",
                Email = "emily.davis@email.com",
                NormalizedEmail = "EMILY.DAVIS@EMAIL.COM",
                EmailConfirmed = true,
                PhoneNumber = "+201234567895",
                PhoneNumberConfirmed = true,
                FirstName = "Emily",
                LastName = "Davis",
                DateOfBirth = new DateTime(1990, 8, 22),
                Gender = "Female",
                Address = "456 Oak Avenue, Alexandria, Egypt",
                CreatedAt = currentTime,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            patientUser2.PasswordHash = hasher.HashPassword(patientUser2, "Patient@123");

            var patientUser3 = new ApplicationUser
            {
                Id = "patient-user-id-003",
                UserName = "mohamed.ahmed",
                NormalizedUserName = "MOHAMED.AHMED",
                Email = "mohamed.ahmed@email.com",
                NormalizedEmail = "MOHAMED.AHMED@EMAIL.COM",
                EmailConfirmed = true,
                PhoneNumber = "+201234567896",
                PhoneNumberConfirmed = true,
                FirstName = "Mohamed",
                LastName = "Ahmed",
                DateOfBirth = new DateTime(1988, 12, 10),
                Gender = "Male",
                Address = "789 Garden City, Giza, Egypt",
                CreatedAt = currentTime,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
            patientUser3.PasswordHash = hasher.HashPassword(patientUser3, "Patient@123");

            // Seed Users
            modelBuilder.Entity<ApplicationUser>().HasData(
                adminUser,
                doctorUser1, doctorUser2, doctorUser3,
                patientUser1, patientUser2, patientUser3
            );

        
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                // Admin Role
                new IdentityUserRole<string>
                {
                    UserId = "admin-user-id-001",
                    RoleId = "1"
                },
                // Doctor Roles
                new IdentityUserRole<string>
                {
                    UserId = "doctor-user-id-001",
                    RoleId = "2"
                },
                new IdentityUserRole<string>
                {
                    UserId = "doctor-user-id-002",
                    RoleId = "2"
                },
                new IdentityUserRole<string>
                {
                    UserId = "doctor-user-id-003",
                    RoleId = "2"
                },
                // Patient Roles
                new IdentityUserRole<string>
                {
                    UserId = "patient-user-id-001",
                    RoleId = "3"
                },
                new IdentityUserRole<string>
                {
                    UserId = "patient-user-id-002",
                    RoleId = "3"
                },
                new IdentityUserRole<string>
                {
                    UserId = "patient-user-id-003",
                    RoleId = "3"
                }
            );

          
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor
                {
                    Id = 1,
                    ApplicationUserId = "doctor-user-id-001",
                    FirstName = "John",
                    LastName = "Smith",
                    Email = "john.smith@clinic.com",
                    Phone = "+201234567891",
                    Specialization = "Cardiology",
                    LicenseNumber = "DOC001",
                    ConsultationFee = 200.00m,
                    WorkingHours = "9:00 AM - 5:00 PM",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Doctor
                {
                    Id = 2,
                    ApplicationUserId = "doctor-user-id-002",
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    Email = "sarah.johnson@clinic.com",
                    Phone = "+201234567892",
                    Specialization = "Pediatrics",
                    LicenseNumber = "DOC002",
                    ConsultationFee = 180.00m,
                    WorkingHours = "10:00 AM - 6:00 PM",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Doctor
                {
                    Id = 3,
                    ApplicationUserId = "doctor-user-id-003",
                    FirstName = "Michael",
                    LastName = "Brown",
                    Email = "michael.brown@clinic.com",
                    Phone = "+201234567893",
                    Specialization = "Dermatology",
                    LicenseNumber = "DOC003",
                    ConsultationFee = 150.00m,
                    WorkingHours = "8:00 AM - 4:00 PM",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Doctor
                {
                    Id = 4,
                    ApplicationUserId = null,
                    FirstName = "David",
                    LastName = "Wilson",
                    Email = "david.wilson@clinic.com",
                    Phone = "+201234567897",
                    Specialization = "Neurology",
                    LicenseNumber = "DOC004",
                    ConsultationFee = 220.00m,
                    WorkingHours = "9:00 AM - 5:00 PM",
                    CreatedAt = currentTime.AddMonths(-2),
                    IsDeleted = true,
                    UpdatedAt = currentTime.AddDays(-10),
                    DeletedAt = currentTime.AddDays(-10)
                }
            );

          
            modelBuilder.Entity<Patient>().HasData(
                new Patient
                {
                    Id = 1,
                    ApplicationUserId = "patient-user-id-001",
                    FirstName = "Robert",
                    LastName = "Wilson",
                    Email = "robert.wilson@email.com",
                    Phone = "+201234567894",
                    DateOfBirth = new DateTime(1985, 5, 15),
                    Gender = "Male",
                    Address = "123 Main Street, Cairo, Egypt",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Patient
                {
                    Id = 2,
                    ApplicationUserId = "patient-user-id-002",
                    FirstName = "Emily",
                    LastName = "Davis",
                    Email = "emily.davis@email.com",
                    Phone = "+201234567895",
                    DateOfBirth = new DateTime(1990, 8, 22),
                    Gender = "Female",
                    Address = "456 Oak Avenue, Alexandria, Egypt",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Patient
                {
                    Id = 3,
                    ApplicationUserId = "patient-user-id-003",
                    FirstName = "Mohamed",
                    LastName = "Ahmed",
                    Email = "mohamed.ahmed@email.com",
                    Phone = "+201234567896",
                    DateOfBirth = new DateTime(1988, 12, 10),
                    Gender = "Male",
                    Address = "789 Garden City, Giza, Egypt",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Patient
                {
                    Id = 4,
                    ApplicationUserId = null,
                    FirstName = "Anna",
                    LastName = "Taylor",
                    Email = "anna.taylor@email.com",
                    Phone = "+201234567898",
                    DateOfBirth = new DateTime(1992, 3, 18),
                    Gender = "Female",
                    Address = "321 Palm Street, Luxor, Egypt",
                    CreatedAt = currentTime.AddMonths(-1),
                    IsDeleted = true,
                    UpdatedAt = currentTime.AddDays(-5),
                    DeletedAt = currentTime.AddDays(-5)
                }
            );

            // Appointments
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment
                {
                    Id = 1,
                    PatientId = 1,
                    DoctorId = 1,
                    AppointmentDate = currentTime.AddDays(1).AddHours(10),
                    Status = "Scheduled",
                    Reason = "Routine heart checkup and consultation",
                    Notes = "Patient has history of hypertension",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Appointment
                {
                    Id = 2,
                    PatientId = 2,
                    DoctorId = 2,
                    AppointmentDate = currentTime.AddDays(2).AddHours(14),
                    Status = "Scheduled",
                    Reason = "Child vaccination and general checkup",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new Appointment
                {
                    Id = 3,
                    PatientId = 3,
                    DoctorId = 3,
                    AppointmentDate = currentTime.AddDays(3).AddHours(11),
                    Status = "Completed",
                    Reason = "Skin allergy treatment",
                    Notes = "Prescribed antihistamine cream",
                    CreatedAt = currentTime.AddDays(-7),
                    IsDeleted = false,
                    UpdatedAt = currentTime.AddDays(-1),
                    DeletedAt = null
                },
                new Appointment
                {
                    Id = 4,
                    PatientId = 1,
                    DoctorId = 2,
                    AppointmentDate = currentTime.AddDays(-2).AddHours(15),
                    Status = "Cancelled",
                    Reason = "Patient unavailable",
                    Notes = "Will reschedule",
                    CreatedAt = currentTime.AddDays(-10),
                    IsDeleted = true,
                    UpdatedAt = currentTime.AddDays(-3),
                    DeletedAt = currentTime.AddDays(-3)
                }
            );

            // Medical Records
            modelBuilder.Entity<MedicalRecord>().HasData(
                new MedicalRecord
                {
                    Id = 1,
                    PatientId = 1,
                    DoctorId = 1,
                    VisitDate = currentTime.AddMonths(-1),
                    Diagnosis = "Stage 1 Hypertension",
                    Treatment = "Prescribed antihypertensive medication and lifestyle modifications",
                    Prescription = "Lisinopril 10mg once daily, Reduce salt intake, Regular exercise",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                },
                new MedicalRecord
                {
                    Id = 2,
                    PatientId = 3,
                    DoctorId = 3,
                    VisitDate = currentTime.AddDays(-1),
                    Diagnosis = "Contact Dermatitis",
                    Treatment = "Topical corticosteroid cream and oral antihistamines",
                    Prescription = "Hydrocortisone cream 1% twice daily, Cetirizine 10mg once daily",
                    CreatedAt = currentTime,
                    IsDeleted = false,
                    UpdatedAt = null,
                    DeletedAt = null
                }
            );
        }
    }
}