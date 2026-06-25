using HiSUP.Models;
using Microsoft.EntityFrameworkCore;

namespace HiSUP.Data
{
    public class HiSUPContext : DbContext
    {
        public HiSUPContext(DbContextOptions<HiSUPContext> options)
            : base(options)
        {
        }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<FeePayment> FeePayments { get; set; }
        public DbSet<FeeStructure> FeeStructure { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Faculty> Faculty { get; set; }
        public DbSet<LibraryItem> LibraryItems { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<DegreeProgram> Programs { get; set; }
        public DbSet<AssessmentMark> AssessmentMarks { get; set; }

        public DbSet<FinalGrade> FinalGrades { get; set; }
    }
    
}