using System.ComponentModel.DataAnnotations;

namespace HiSUP.Models
{
    public class FeeStructure
    {
        [Key]
        public int FeeID { get; set; }

        public int ProgramID { get; set; }

        public int Semester { get; set; }

        public decimal TuitionFee { get; set; }

        public decimal AdmissionFee { get; set; }

        public decimal LibraryFee { get; set; }

        public decimal SportsFee { get; set; }

        public decimal TotalAmount { get; set; }
    }
}