using System.ComponentModel.DataAnnotations;

namespace HiSUP.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        public string? RollNo { get; set; }

        public string? CNIC { get; set; }

        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Password { get; set; }

        public string? Phone { get; set; }

        public string? Gender { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        public string? Status { get; set; } = "Active";

        public decimal? CGPA { get; set; }

        public int DepartmentID { get; set; }

        public int ProgramID { get; set; }

        public string? ProgramName { get; set; }

        public string? Batch { get; set; }

        public string? Section { get; set; }
    }
}