using HealthSync.Core.consts;
using HealthSync.Core.Models.Auth;
using HealthSync.Core.Models.Basic;
using HealthSync.Core.Models.Relations;
using HealthSync.HealthSync.core.Models.Auth;
using HealthSync.HealthSync.core.Models.Basic;
using HealthSync.HealthSync.core.Models.Relations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HealthSync.InfraStructure
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole, string>

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Auth Models
        public DbSet<Admin> Admins { get; set; }
        public DbSet<ClinicManager> ClinicManagers { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }

        // Basic Models
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Disease> Diseases { get; set; }
        public DbSet<EmployeeHealthRecord> EmployeeHealthRecords { get; set; }
        public DbSet<Family> Families { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Symptom> Symptoms { get; set; }
        public DbSet<VitalSign> VitalSigns { get; set; }

        // Relations
        public DbSet<Appointment> Appointments { get; set; } //Done
        public DbSet<DiseaseMedication> DiseaseMedications { get; set; } //Done
        public DbSet<DiseaseSymptom> DiseaseSymptoms { get; set; } //Done
        public DbSet<DiseaseMedicine> DiseaseMedicines { get; set; } //Done
        public DbSet<DoctorClinic> DoctorClinics { get; set; } //Done
        public DbSet<DoctorNote> DoctorNotes { get; set; } // Logical Problem (Not Many to Many)
        public DbSet<DoctorPatient> DoctorPatients { get; set; } //Done
        public DbSet<HealthAlert> HealthAlerts { get; set; } // need to be modified in ERD
        public DbSet<PatientReport> PatientReports { get; set; } //Done

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Define relationships here using Fluent API

            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Patients)
                .WithMany(p => p.Doctors)
                .UsingEntity<DoctorPatient>(
                    dp => dp
                        .HasOne(dp => dp.Patient)
                        .WithMany(p => p.PatientDoctors)
                        .HasForeignKey(dp => dp.Patient_ID),
                    dp => dp
                        .HasOne(dp => dp.Doctor)
                        .WithMany(d => d.DoctorPatients)
                        .HasForeignKey(dp => dp.Doctor_ID),
                    dp => dp.HasKey(dp => dp.DoctorPatient_ID)
                );
           
            //DiseaseSymptom
            modelBuilder.Entity<Disease>()
                .HasMany(d => d.Symptoms)
                .WithMany(s => s.Diseases)
                .UsingEntity<DiseaseSymptom>(
                    ds => ds
                        .HasOne(ds => ds.Symptom)
                        .WithMany(s => s.SymptomDiseases)
                        .HasForeignKey(ds => ds.Symptom_ID),
                    ds => ds
                        .HasOne(ds => ds.Disease)
                        .WithMany(d => d.DiseaseSymptoms)
                        .HasForeignKey(ds => ds.Disease_ID),
                    ds => ds.HasKey(ds => new { ds.Disease_ID, ds.Symptom_ID })
                );

            //!DiseaseMedicine
            modelBuilder.Entity<Disease>()
                .HasMany(d => d.Medicines)
                .WithMany(m => m.Diseases)
                .UsingEntity<DiseaseMedicine>(
                    dm => dm
                        .HasOne(dm => dm.Medicine)
                        .WithMany(m => m.MedicineDiseases)
                        .HasForeignKey(dm => dm.Medicine_ID),
                    dm => dm
                        .HasOne(dm => dm.Disease)
                        .WithMany(d => d.DiseaseMedicines)
                        .HasForeignKey(dm => dm.Disease_ID),
                    dm => dm.HasKey(dm => new { dm.Disease_ID, dm.Medicine_ID })
                );


            //!DoctorClinic
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Clinics)
                .WithMany(c => c.Doctors)
                .UsingEntity<DoctorClinic>(
                    dc => dc
                        .HasOne(dc => dc.Clinic)
                        .WithMany(c => c.ClinicDoctors)
                        .HasForeignKey(dc => dc.Clinic_ID),
                    dc => dc
                        .HasOne(dc => dc.Doctor)
                        .WithMany(d => d.DoctorClinics)
                        .HasForeignKey(dc => dc.Doctor_ID),
                    dc => dc.HasKey(dc => new { dc.Doctor_ID, dc.Clinic_ID })
                );

            //!Appointment
            modelBuilder.Entity<DoctorClinic>()
                .HasMany(dc => dc.Patients)
                .WithMany(p => p.DoctorClinics)
                .UsingEntity<Appointment>(
                    a => a
                        .HasOne(a => a.Patient)
                        .WithMany(d => d.Appointments)
                        .HasForeignKey(a => a.Doctor_ID),
                    a => a
                        .HasOne(a => a.DoctorClinic)
                        .WithMany(dc => dc.Appointments)
                        .HasForeignKey(a => new { a.Doctor_ID, a.Clinic_ID }),
                    a => a.HasKey(a => new { a.Clinic_ID, a.Patient_ID, a.Doctor_ID })
                );

            // //!Appointment 
            // modelBuilder.Entity<Patient>()
            // .HasMany(p => p.DoctorClinics)
            // .WithMany(a => a.Patients)
            // .UsingEntity<Appointment>(

            //     a => a
            //         .HasOne(a => a.DoctorClinic)
            //         .WithMany(dc => dc.Appointments)
            //         .HasForeignKey(a => a.DoctorClinic_ID),

            //     a => a
            //         .HasOne(a => a.Patient)
            //         .WithMany(d => d.Appointments)
            //         .HasForeignKey(a => a.Doctor_ID),


            //     a => a.HasKey(a => new { a.Clinic_ID, a.Patient_ID, a.Doctor_ID })
            // );

            modelBuilder.Entity<DoctorClinic>()
                .HasKey(dc => new { dc.Doctor_ID, dc.Clinic_ID });

            modelBuilder.Entity<Appointment>()
                .HasKey(a => new { a.Clinic_ID, a.Patient_ID, a.Doctor_ID });

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.DoctorClinic)
                .WithMany(dc => dc.Appointments)
                .HasForeignKey(a => new { a.Doctor_ID, a.Clinic_ID }) // Matches DoctorClinic composite key
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.Patient_ID)
                .OnDelete(DeleteBehavior.Cascade);

            //!DiseaseMedication
            modelBuilder.Entity<Medicine>()
                .HasMany(m => m.PatientReports)
                .WithMany(pr => pr.Medicines)
                .UsingEntity<DiseaseMedication>(
                    dm => dm
                        .HasOne(dm => dm.PatientReport)
                        .WithMany(pr => pr.DiseaseMedications)
                        .HasForeignKey(dm => dm.PatientReport_ID),
                    dm => dm
                        .HasOne(dm => dm.Medicine)
                        .WithMany(m => m.DiseaseMedications)
                        .HasForeignKey(dm => dm.Medicine_ID),
                    dm => dm.HasKey(dm => new { dm.Medicine_ID, dm.PatientReport_ID })
                );

            //!PatientReport
            modelBuilder.Entity<Disease>()
                .HasMany(d => d.DoctorPatients)
                .WithMany(dp => dp.Diseases)
                .UsingEntity<PatientReport>(
                    pr => pr
                        .HasOne(pr => pr.DoctorPatient)
                        .WithMany(dp => dp.PatientReports)
                        .HasForeignKey(pr => pr.PatientReport_ID),
                    pr => pr
                        .HasOne(pr => pr.Disease)
                        .WithMany(d => d.PatientReports)
                        .HasForeignKey(pr => pr.Disease_ID),
                    pr => pr.HasKey(pr => new { pr.Disease_ID, pr.DoctorPatient_ID })
                );

            //!DoctorNotes // There is Logical Problem here
            // modelBuilder.Entity<Patient>()
            // .HasMany(p => p.Appointments)
            // .WithMany(a => a.Patie)
            // .UsingEntity<Appointment>(

            //     a => a
            //         .HasOne(a => a.DoctorClinic)
            //         .WithMany(dc => dc.Appointments)
            //         .HasForeignKey(a => a.DoctorClinic_ID),

            //     a => a
            //         .HasOne(a => a.Patient)
            //         .WithMany(d => d.Appointments)
            //         .HasForeignKey(a => a.Doctor_ID),


            //     a => a.HasKey(a => new { a.Clinic_ID, a.Patient_ID, a.Doctor_ID })
            // );


            modelBuilder.Entity<Patient>().HasOne(P => P.Family).WithMany(F => F.Patients)
                .HasForeignKey(p => new {p.Family_ID,p.Patient_ID});

            modelBuilder.Entity<Family>().HasKey(F => new { F.Family_ID, F.Patient_ID });


            //One to many Relations
            modelBuilder.Entity<PatientReport>()
                .HasOne(pr => pr.DoctorPatient)
                .WithMany(dp => dp.PatientReports)
                .HasForeignKey(pr => pr.DoctorPatient_ID);

            modelBuilder.Entity<PatientReport>() //! Should be MANY TO MANY
                .HasOne(pr => pr.Disease)
                .WithMany(d => d.PatientReports)
                .HasForeignKey(pr => pr.Disease_ID);

            modelBuilder.Entity<VitalSign>()
                .HasOne(vs => vs.Patient)
                .WithMany(p => p.VitalSigns)
                .HasForeignKey(vs => vs.Patient_ID);


            modelBuilder.Entity<Clinic>()
                .HasOne(c => c.Organization)
                .WithMany(o => o.Clinics)
                .HasForeignKey(c => c.Organization_ID);

            //primary Key assigns
            
           
            modelBuilder.Entity<ClinicManager>().HasKey(cm => cm.Manager_ID);

            modelBuilder.Entity<Doctor>().HasKey(d => d.Doctor_ID);
            modelBuilder.Entity<Admin>().HasKey(a=>a.Admin_ID);
            modelBuilder.Entity<Patient>().HasKey(p => p.Patient_ID);

            modelBuilder.Entity<Patient>().HasOne(p => p.UserInformation).WithOne()
                .HasForeignKey<Patient>(p => p.Patient_ID);
            modelBuilder.Entity<Doctor>().HasOne(p => p.UserInformation).WithOne() //Doctor
                .HasForeignKey<Doctor>(p => p.Doctor_ID).OnDelete(DeleteBehavior.NoAction);
            
            modelBuilder.Entity<Admin>().HasOne(p => p.User_Information).WithOne() //Admin
                .HasForeignKey<Admin>(p => p.Admin_ID).OnDelete(DeleteBehavior.NoAction);
            
            modelBuilder.Entity<User>().HasKey(u => u.Id);

            modelBuilder.Entity<Clinic>().HasKey(c => c.Clinic_ID);

            modelBuilder.Entity<Disease>().HasKey(d => d.Disease_ID);

            modelBuilder.Entity<EmployeeHealthRecord>().HasKey(ehr => ehr.Record_ID);


            modelBuilder.Entity<MedicalHistory>().HasKey(mh => mh.MedicalHistory_ID);

            modelBuilder.Entity<MedicalRecord>().HasKey(mr => mr.MedicalRecord_ID);

            modelBuilder.Entity<Medicine>().HasKey(m => m.Medicine_ID);

            modelBuilder.Entity<Symptom>().HasKey(s => s.Symptom_ID);

            modelBuilder.Entity<VitalSign>().HasKey(vs => vs.VitalSign_ID);
            modelBuilder.Entity<Organization>().HasKey(O => O.Organization_ID);
            modelBuilder.Entity<DiseaseMedication>().HasKey(e => e.Medication_ID);
            modelBuilder.Entity<DoctorNote>().HasKey(e => e.Note_ID);
            modelBuilder.Entity<HealthAlert>().HasKey(e => e.Alert_ID);
            modelBuilder.Entity<PatientReport>().HasKey(e => e.PatientReport_ID);

            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = "30BE73FD-027F-4926-8E7F-772477712B4D",
                    Name = UserTypesEnum.Admin.Name, NormalizedName = UserTypesEnum.Admin.NormalizedName
                },
                new IdentityRole
                {
                    Id = "E704ED93-5318-4720-B4FF-FBAAB3392A59",
                    Name = UserTypesEnum.Patient.Name,
                    NormalizedName = UserTypesEnum.Patient.NormalizedName
                },
                new IdentityRole
                {
                    Id = "C9184871-37B0-4D1B-A04F-DAB419439B4B",
                    Name = UserTypesEnum.Doctor.Name,
                    NormalizedName = UserTypesEnum.Doctor.NormalizedName
                },
                new IdentityRole
                {
                    Id = "9CA13987-DDE0-4926-9305-2607AE6B01C9",
                    Name = UserTypesEnum.ClinicManager.Name,
                    NormalizedName = UserTypesEnum.ClinicManager.NormalizedName
                },
            };
            modelBuilder.Entity<IdentityRole>().HasData(roles);
        }
    }
}