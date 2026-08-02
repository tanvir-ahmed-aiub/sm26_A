using System.ComponentModel.DataAnnotations;

namespace IntroWebAPI.Models
{
    public class CourseModel
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public int DeptId { get; set; }
    }
}
