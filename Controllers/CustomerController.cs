
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieApplication.Data;
using MovieApplication.Models;

namespace MovieApplication.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CustomerController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()




        {
            var customers = _db.Customers
                .Include(c => c.Membershipstype)
                .ToList();

            return View(customers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var members = _db.Membershipstypes.ToList();

            ViewBag.member = members.Select(m => new SelectListItem
            {
                Text = m.Name,
                Value = m.Id.ToString()
            }).ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                var members = _db.Membershipstypes.ToList();

                ViewBag.member = members.Select(m => new SelectListItem
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                }).ToList();

                return View(c);
            }

            _db.Customers.Add(c);
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
