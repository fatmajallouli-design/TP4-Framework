using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;

namespace ASPCoreFirstApp.Controllers
{
    // TP4 : le contrôleur passe par ICustomerService, plus par RentalDbContext
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customers;

        public CustomerController(ICustomerService customers)
        {
            _customers = customers;
        }

        // Afficher les clients
        public async Task<IActionResult> Index()
        {
            var customers = await _customers.GetAllAsync();
            return View(customers);
        }

        // Afficher le formulaire
        public async Task<IActionResult> Create()
        {
            await LoadMembershipsAsync();
            return View();
        }

        // Enregistrer un client
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                await LoadMembershipsAsync();

                ViewBag.Errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return View(c);
            }

            await _customers.CreateAsync(c);

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadMembershipsAsync()
        {
            var memberships = await _customers.GetMembershipsAsync();

            ViewBag.Memberships = memberships
                .Select(m => new SelectListItem
                {
                    Text = m.Name,
                    Value = m.Id.ToString()
                })
                .ToList();
        }
    }
}
