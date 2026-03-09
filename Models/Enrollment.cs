using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StudentEnroll.Models
{
    public class Enrollment
    {
        [Key]
        public int Enroll_Id { get; set; }

        public int Student_Id { get; set; }

        public int Courses_Id { get; set; }

        public DateTime Enroll_Date { get; set; }

        public string Status { get; set; }

        [ForeignKey("Student_Id")]
        public Student? Student { get; set; }

        [ForeignKey("Courses_Id")]
        public Courses? Courses { get; set; }
    }
}
