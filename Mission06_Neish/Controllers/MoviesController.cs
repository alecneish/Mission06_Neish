using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mission06_Neish.Models;

namespace Mission06_Neish.Controllers;

public class MoviesController : Controller
{
    private readonly MovieCollectionContext _context;

    public MoviesController(MovieCollectionContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Genres = new SelectList(_context.Genres.OrderBy(g => g.GenreName), "GenreId", "GenreName");
        return View();
    }

    [HttpPost]
    public IActionResult Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Genres = new SelectList(_context.Genres.OrderBy(g => g.GenreName), "GenreId", "GenreName");
        return View(movie);
    }
}