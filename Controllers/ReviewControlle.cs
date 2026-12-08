using Microsoft.AspNetCore.Mvc;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;

namespace ASPCoreFirstApp.Controllers
{
    // TP4 : le contrôleur passe par ReviewService → IReviewRepository → MongoDB
    public class ReviewController : Controller
    {
        private readonly ReviewService _reviews;

        public ReviewController(ReviewService reviews)
        {
            _reviews = reviews;
        }

        // Afficher tous les avis
        public async Task<IActionResult> Index()
        {
            var reviews = await _reviews.GetAllAsync();
            return View(reviews);
        }

        // Afficher le formulaire d'ajout
        public IActionResult Create()
        {
            return View();
        }

        // Ajouter un avis dans MongoDB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (!ModelState.IsValid)
                return View(review);

            await _reviews.AddAsync(review);

            return RedirectToAction(nameof(Index));
        }
    }
}
