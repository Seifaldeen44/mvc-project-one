using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITIEntities.Data
{
    //public class ApplicationUser :IdentityUser
    //{
    //    public  int Age { get; set; }
    //}
    public class ITIContext:IdentityDbContext//<ApplicationUser>//this means that i want to have the prop of age with the User table that created automatically by Identity
    {
        public ITIContext()
        {
            
        }
        public ITIContext(DbContextOptions options):base(options)
        {
            
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<StudentCourse> StudentCourses { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog = DbMvcProjectDemo;Integrated Security=True;Encrypt = True;TrustServerCertificate=True");
            optionsBuilder.LogTo(Console.WriteLine,LogLevel.Information);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //this is very obvious that this is to make sure what roles specifically we need in our system
            modelBuilder.Entity<IdentityRole>(r =>
            {
                r.HasData(new IdentityRole() {Name = "Admin", NormalizedName = "admin" });
                r.HasData(new IdentityRole() {Name = "Instructor" , NormalizedName = "instructor" });
                r.HasData(new IdentityRole() { Name = "Student", NormalizedName = "student" });
            });
            modelBuilder.Entity<StudentCourse>(s =>
            {
                s.HasKey(s => new { s.StudentId, s.CrsNo });///////composit key

            });
            modelBuilder.Entity<Course>(s=>
            {
                s.HasKey(s => s.CrsId);
                s.Property(s => s.CrsId)
                .ValueGeneratedNever();//make sure it is not identity
                s.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(50);
            }
            );
            base.OnModelCreating(modelBuilder);
        }
    }
}
