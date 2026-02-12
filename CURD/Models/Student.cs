using System.ComponentModel.DataAnnotations;

namespace CURD.Models
{
    public class Student
    {
        public int Id { get; set; } // Primary Key

        [Required]
        public string Name { get; set; }

        [Range(18, 100)]
        public int Age { get; set; }

        public string Course { get; set; }
    }
}
