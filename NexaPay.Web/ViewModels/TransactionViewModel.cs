namespace NexaPay.Web.ViewModels
{
    public class TransactionViewModel
    {
        public string Type { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string? Method { get; set; }

        public DateTime? Date { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}