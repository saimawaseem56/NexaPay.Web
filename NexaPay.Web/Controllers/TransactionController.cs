using Microsoft.AspNetCore.Mvc;
using NexaPay.Web.Data;
using NexaPay.Web.ViewModels;

namespace NexaPay.Web.Controllers
{
    public class TransactionController : Controller
    {
        private readonly NexaPayDbContext _context;

        public TransactionController(NexaPayDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }


            var wallet = _context.Wallets
                .FirstOrDefault(x => x.CustomerId == customerId);


            if (wallet == null)
            {
                return NotFound();
            }


            List<TransactionViewModel> history = new();


            // Add Money History
            var addMoneyList = _context.AddMoneys
                .Where(x => x.WalletId == wallet.WalletId)
                .ToList();


            foreach (var item in addMoneyList)
            {
                history.Add(new TransactionViewModel
                {
                    Type = "Add Money",
                    Amount = item.Amount,
                    Method = item.PaymentMethod,
                    Date = item.AddedDate,
                    Status = "Completed"
                });
            }



            // Send Money History
            var sendMoneyList = _context.Transactions
                .Where(x => x.SenderWalletId == wallet.WalletId)
                .ToList();


            foreach (var item in sendMoneyList)
            {
                history.Add(new TransactionViewModel
                {
                    Type = "Send Money",
                    Amount = item.Amount,
                    Method = "Wallet Transfer",
                    Date = item.TransactionDate,
                    Status = item.Status ?? "Completed"
                });
            }



            return View(history
                .OrderByDescending(x => x.Date)
                .ToList());
        }
    }
}