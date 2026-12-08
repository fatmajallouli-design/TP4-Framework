using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers;

// TP4 : le contrôleur passe par le service, plus par ApplicationDbContext
public class GenreController : Controller
{
    private readonly IGenreService _genres;
    public GenreController(IGenreService genres) => _genres = genres;

    [AllowAnonymous]
    public async Task<IActionResult> Index()
        => View(await _genres.GetAllAsync());

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!ModelState.IsValid) return View(genre);

        await _genres.CreateAsync(genre);

        TempData["GenreSuccess"] = "Le genre a été créé avec succès.";
        return RedirectToAction(nameof(Index));
    }

    // Suppression (Admin) : refusée si le genre contient des films (requête 8 : Any + All)
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await _genres.DeleteAsync(id);

        if (success)
            TempData["GenreSuccess"] = "Le genre a été supprimé.";
        else
            TempData["GenreError"] = error;

        return RedirectToAction(nameof(Index));
    }
}
