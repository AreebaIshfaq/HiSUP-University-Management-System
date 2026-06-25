using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HiSUP.Models
{
    [Table("Programs")]
    public class DegreeProgram
    {
        [Key]
        public int ProgramID { get; set; }

        public string? ProgramCode { get; set; }

        public string? ProgramName { get; set; }

        public int DepartmentID { get; set; }

        public int? DurationYears { get; set; }
    }
}