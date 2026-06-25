using System.ComponentModel.DataAnnotations;

namespace HiSUP.Models
{
    public class FinalGrade
    {
        [Key]
        public int FinalGradeID { get; set; }

        public int EnrollmentID { get; set; }

        public decimal QuizWeighted { get; set; }

        public decimal AssignmentWeighted { get; set; }

        public decimal MidWeighted { get; set; }

        public decimal FinalWeighted { get; set; }

        public decimal TotalMarks { get; set; }

        public string GradeLetter { get; set; }

        public decimal GPA { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}