using System.ComponentModel.DataAnnotations;

namespace StudentEnroll.Models
{
    public class Courses
    {
        [Key]
        public int Courses_Id { get; set; }

        public string Courses_Name { get; set; }

        public string Courses_Detail { get; set; }

        public int Credit { get; set; }

        public string Room { get; set; }
    }
}