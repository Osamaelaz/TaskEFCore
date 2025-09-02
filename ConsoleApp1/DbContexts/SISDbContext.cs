using Microsoft.EntityFrameworkCore;
using SIS.Configurations;
using SIS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SIS.DbContexts
{
    internal class SISDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;Database=SISDb;Trusted_Connection=true;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Student> Students{ get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<CourseSchedules> CourseSchedules { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<SubMissions> subMissions { get; set; }
        public DbSet<ExamResults> ExamResults { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookLoans> bookLoans { get; set; }
        public DbSet<Assigment> Assigments { get; set; }
        public DbSet<ClassRoom> classRooms { get; set; }
        public DbSet<Library> Libraries { get; set; }












    }
}
