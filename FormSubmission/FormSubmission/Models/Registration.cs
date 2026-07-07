
using FormSubmission.Validations;
using System.ComponentModel.DataAnnotations;

namespace FormSubmission.Models
{
    public class Registration
    {
        [Required(ErrorMessage = "Please provide name")]
        [StringLength(100, ErrorMessage ="Name cant be more than 100")]
        public string Name { get; set; }
        [Required]
        [StringLength(15, MinimumLength =5)]
        public string Uname { get; set; }
        [Required]
        //[RegularExpression("")]
        public string Id { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public string Profession { get; set; }
        [Required]
        public string[] Hobbies { get; set; }
        [Required]
        [Range(1,40)]
        public int Roll { get; set; }
        [ValidateDob]
        public DateTime Dob { get; set; }

    }
}
