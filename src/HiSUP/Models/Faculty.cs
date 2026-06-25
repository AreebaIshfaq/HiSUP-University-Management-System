using System.ComponentModel.DataAnnotations;

namespace HiSUP.Models
{
    public class Faculty
    {
        [Key]
        public int FacultyID { get; set; }

        public string? FacultyCode { get; set; }

        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Password { get; set; }

        public string? Phone { get; set; }

        public string? CNIC { get; set; }

        public string? DepartmentName { get; set; }

        public string? Designation { get; set; }

        public int DepartmentID { get; set; }

        public DateTime HireDate { get; set; } = DateTime.Now;

        public string? Status { get; set; } = "Active";
    }
}