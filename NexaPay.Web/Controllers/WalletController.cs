using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NexaPay.Web.Data;

namespace NexaPay.Web.Controllers
{
    public class WalletController : Controller
    {
        private readonly NexaPayDbContext _context;

        public WalletController(NexaPayDbContext context)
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
                .Include(x => x.Customer)
                .FirstOrDefault(x => x.CustomerId == customerId);


            if (wallet == null)
            {
                return NotFound();
            }


            return View(wallet);
        }
    }
}