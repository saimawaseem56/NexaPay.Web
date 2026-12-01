using System.ComponentModel.DataAnnotations;

namespace NexaPay.Web.ViewModels
{
    public class SendMoneyViewModel
    {
        [Required]
        [Display(Name = "Receiver Phone Number")]
        public string ReceiverPhone { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000000)]
        public decimal Amount { get; set; }
    }
}