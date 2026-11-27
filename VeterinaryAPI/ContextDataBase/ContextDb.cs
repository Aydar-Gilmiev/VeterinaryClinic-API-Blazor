using Microsoft.EntityFrameworkCore;
using VeterinaryAPI.Models;

namespace VeterinaryAPI.ContextDataBase;

public class ContextDb : DbContext
{
    public ContextDb(DbContextOptions<ContextDb> options) : base(options)
    {
    }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<PatientOwner> PatientOwners { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<MedicalRecord> MedicalRecords { get; set; }
    public DbSet<ClinicService> ClinicServices { get; set; }
    public DbSet<VisitService> VisitServices { get; set; }
    public DbSet<Vaccination> Vaccinations { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Payment> Payments { get; set; }
}
