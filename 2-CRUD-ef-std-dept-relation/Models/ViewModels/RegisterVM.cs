using System.ComponentModel.DataAnnotations;

namespace _2_CRUD_ef_std_dept_relation.Models.ViewModels
{
    public class RegisterVM
    {
        [Required]
        [EmailAddress]
        public string UserName { get; set; }

        [Required, MinLength(3), MaxLength(20)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare("Password", ErrorMessage = "Passwords don't match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
