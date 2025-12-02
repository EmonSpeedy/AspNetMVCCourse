using StudentPortal.Custom_Attributes;
using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }
        [Required]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 10 in length.")]
        public string Name { get; set; }
        //[Required(ErrorMessage ="Age is required.")]
        //[Range(22, 30, ErrorMessage = "Age must be between 22 and 30.")]
        //public int? Age { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [UniqueEmail]
        public string Email { get; set; }
        //[Required]
        //public int PassingYear { get; set; }
        //[Required]
        //public string Password { get; set; }
        //[Required]
        //[Compare("Password", ErrorMessage = "Passwords do not match.")]
        //public string ConfirmPassword { get; set; }
    }
}
