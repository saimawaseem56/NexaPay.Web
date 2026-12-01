using Microsoft.AspNetCore.Mvc;
using NexaPay.Web.Data;
using NexaPay.Web.Models;
using NexaPay.Web.ViewModels;

namespace NexaPay.Web.Controllers
{
    public class SendMoneyController : Controller
    {
        private readonly NexaPayDbContext _context;

        public SendMoneyController(NexaPayDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(SendMoneyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Sender Wallet
            var senderWallet = _context.Wallets
                .FirstOrDefault(x => x.CustomerId == customerId);

            if (senderWallet == null)
            {
                return NotFound();
            }

            // Receiver Customer by Phone Number
            var receiverCustomer = _context.Customers
                .FirstOrDefault(x => x.Phone == model.ReceiverPhone);

            if (receiverCustomer == null)
            {
                TempData["Error"] = "Receiver not found.";
                return View(model);
            }

            // User apne aap ko money send na kar sake
            if (receiverCustomer.CustomerId == customerId)
            {
                TempData["Error"] = "You cannot send money to yourself.";
                return View(model);
            }

            // Receiver Wallet
            var receiverWallet = _context.Wallets
                .FirstOrDefault(x => x.CustomerId == receiverCustomer.CustomerId);

            if (receiverWallet == null)
            {
                TempData["Error"] = "Receiver wallet not found.";
                return View(model);
            }

            // Balance Check
            decimal senderBalance = senderWallet.Balance ?? 0;

            if (senderBalance < model.Amount)
            {
                TempData["Error"] = "Insufficient Balance.";
                return View(model);
            }

            // Update Balances
            senderWallet.Balance = senderBalance - model.Amount;
            receiverWallet.Balance = (receiverWallet.Balance ?? 0) + model.Amount;

            // Save Transaction
            Transaction transaction = new Transaction
            {
                SenderWalletId = senderWallet.WalletId,
                ReceiverWalletId = receiverWallet.WalletId,
                Amount = model.Amount,
                TransactionType = "Send Money",
                TransactionDate = DateTime.Now,
                Status = "Completed"
            };

            _context.Transactions.Add(transaction);

            _context.SaveChanges();

            TempData["Success"] = "Money sent successfully.";

            return RedirectToAction("Index", "Wallet");
        }
    }
}