using System.ComponentModel.DataAnnotations;

namespace HiSUP.Models
{
    public class AssessmentMark
    {
        [Key]
        public int AssessmentID { get; set; }

        public int EnrollmentID { get; set; }

        public string AssessmentType { get; set; }

        public int? AssessmentNo { get; set; }

        public decimal MarksObtained { get; set; }

        public decimal TotalMarks { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}