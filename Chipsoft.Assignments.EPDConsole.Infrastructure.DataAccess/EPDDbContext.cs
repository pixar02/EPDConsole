using Chipsoft.Assignments.EPDConsole.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chipsoft.Assignments.EPDConsole.Infrastructure.DataAccess
{
    public class EPDDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }


        // The following configures EF to create a Sqlite database file in the
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite($"Data Source=epd.db");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Patient>().HasKey(patient => patient.Id);
            modelBuilder.Entity<Doctor>().HasKey(doctor => doctor.Id);

            modelBuilder.Entity<Appointment>().HasKey(appointment => appointment.Id);
            modelBuilder.Entity<Appointment>().HasOne<Patient>().WithMany(patient => patient.Appointments);
            modelBuilder.Entity<Appointment>().HasOne<Doctor>().WithMany(doctor => doctor.Appointments);
        }
    }
}