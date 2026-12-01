using System.ComponentModel.DataAnnotations;

namespace NexaPay.Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; } = null!;


        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;


        [Required]
        public string Phone { get; set; } = null!;


        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}