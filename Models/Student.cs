using System.ComponentModel.DataAnnotations;
namespace StudentEnroll.Models
{
    public class Student
    {
        [Key]
        public int Student_Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string Major { get; set; }

        public string Email { get; set; }
    }
}
