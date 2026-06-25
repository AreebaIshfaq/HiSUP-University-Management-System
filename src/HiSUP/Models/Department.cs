using System.ComponentModel.DataAnnotations;

namespace HiSUP.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }

        public string? DepartmentName { get; set; }

        public string? DepartmentCode { get; set; }

        public string? Location { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}