using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Data
{
    
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {

        }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Bill> Bills{ get; set; }
         
        public DbSet<Payment> Payments{ get; set; }
        public DbSet<Department> Departments{ get; set; }
        public DbSet<Staff> Staffs{ get; set; }
        public DbSet<Schedule> Schedules { get; set; }

       
        public DbSet<Admin> Admins{ get; set; }
          public DbSet<Otp> Otps{ get; set; }

      //  public DbSet<Report> Reports{ get; set; }

      

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("server=LIN-5CD52726CY;database=Hosp_Management;Integrated Security=true;TrustServerCertificate=true;");
            }
        }
 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          /*   modelBuilder.Entity<Doctor>().HasKey(d => d.DoctorID);
        modelBuilder.Entity<Schedule>().HasKey(s => s.ScheduleID);

        modelBuilder.Entity<Schedule>()
            .HasOne(s => s.Doctor)
            .WithMany()
            .HasForeignKey(s => s.DoctorID);

        base.OnModelCreating(modelBuilder);
             base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Patient)
                .WithMany()
                .HasForeignKey(p => p.PatientID)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes
*/
            // Additional model configuration
           /* modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Schedules)
                .WithOne(s => s.Doctor)
                .HasForeignKey(s => s.DoctorID);*/

           
            
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    adminID = 1,
                    username = "adminn",
                    password = "admin@123",
                    userType = "Admin"
                }
            );
        }
        
       

  
    }
}