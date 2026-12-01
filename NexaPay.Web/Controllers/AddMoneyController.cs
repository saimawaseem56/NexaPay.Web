using Microsoft.AspNetCore.Mvc;
using NexaPay.Web.Data;
using NexaPay.Web.Models;

namespace NexaPay.Web.Controllers
{
    public class AddMoneyController : Controller
    {
        private readonly NexaPayDbContext _context;

        public AddMoneyController(NexaPayDbContext context)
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

        [ValidateAntiForgeryToken]

        [HttpPost]
        public IActionResult Index(decimal amount, string paymentMethod)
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


            AddMoney addMoney = new AddMoney
            {
                WalletId = wallet.WalletId,
                Amount = amount,
                PaymentMethod = paymentMethod,
                AddedDate = DateTime.Now
            };


            _context.AddMoneys.Add(addMoney);


            wallet.Balance += amount;


            _context.SaveChanges();


            return RedirectToAction("Index", "Wallet");
        }

    }
}