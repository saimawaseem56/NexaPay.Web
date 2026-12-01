using Microsoft.AspNetCore.Mvc;
using NexaPay.Web.Data;
using NexaPay.Web.Models;
using NexaPay.Web.ViewModels;

namespace NexaPay.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly NexaPayDbContext _context;

        public AccountController(NexaPayDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                Customer customer = new Customer
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Password = model.Password,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                // Save Customer
                _context.Customers.Add(customer);
                _context.SaveChanges();

                // Create Wallet
                Wallet wallet = new Wallet
                {
                    CustomerId = customer.CustomerId,
                    Balance = 0,
                    CreatedDate = DateTime.Now
                };

                _context.Wallets.Add(wallet);
                _context.SaveChanges();

                TempData["Success"] = "Register Successful";

                return RedirectToAction("Register");
            }

            return View(model);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var customer = _context.Customers
                    .FirstOrDefault(x =>
                        x.Email == model.Email &&
                        x.Password == model.Password);


                if (customer != null)
                {
                    HttpContext.Session.SetInt32(
                        "CustomerId",
                        customer.CustomerId
                    );

                    return RedirectToAction(
                        "Index",
                        "Wallet"
                    );
                }


                ViewBag.Error = "Invalid Email or Password";
            }

            return View(model);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

    }
}