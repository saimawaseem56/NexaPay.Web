using System.ComponentModel.DataAnnotations;

namespace NexaPay.Web.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required]
        [Display(Name = "Current Password")]
        public string CurrentPassword { get; set; } = string.Empty;


        [Required]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = string.Empty;


        [Required]
        [Compare("NewPassword", ErrorMessage = "Password does not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}