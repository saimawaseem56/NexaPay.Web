using Microsoft.AspNetCore.Mvc;
using NexaPay.Web.Data;
using NexaPay.Web.Models;
using NexaPay.Web.ViewModels;

namespace NexaPay.Web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly NexaPayDbContext _context;

        public ProfileController(NexaPayDbContext context)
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


            var customer = _context.Customers
                .FirstOrDefault(x => x.CustomerId == customerId);


            if (customer == null)
            {
                return NotFound();
            }


            return View(customer);
        }



        // GET: Edit Profile

        [HttpGet]
        public IActionResult Edit()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }


            var customer = _context.Customers
                .FirstOrDefault(x => x.CustomerId == customerId);


            if (customer == null)
            {
                return NotFound();
            }


            return View(customer);
        }



        // POST: Edit Profile

        [HttpPost]
        public IActionResult Edit(Customer model)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");


            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }


            var customer = _context.Customers
                .FirstOrDefault(x => x.CustomerId == customerId);


            if (customer == null)
            {
                return NotFound();
            }


            customer.FullName = model.FullName;
            customer.Email = model.Email;
            customer.Phone = model.Phone;


            _context.SaveChanges();


            TempData["Success"] = "Profile updated successfully";


            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }



        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerId");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }


            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var customer = _context.Customers
                .FirstOrDefault(x => x.CustomerId == customerId);


            if (customer == null)
            {
                return NotFound();
            }



            if (customer.Password != model.CurrentPassword)
            {
                TempData["Error"] = "Current password is incorrect.";
                return View(model);
            }



            customer.Password = model.NewPassword;


            _context.SaveChanges();


            TempData["Success"] = "Password changed successfully.";

            return RedirectToAction("Index");
        }
    }
}