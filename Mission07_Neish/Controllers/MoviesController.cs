using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mission07_Neish.Models;

namespace Mission07_Neish.Controllers;

public class MoviesController : Controller
{
    private readonly MovieCollectionContext _context;

    public MoviesController(MovieCollectionContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var movies = _context.Movies
            .OrderBy(m => m.Title)
            .ToList();

        ViewBag.CategoryNameById = _context.Categories
            .ToDictionary(c => c.CategoryId, c => c.CategoryName);

        return View(movies);
    }

    [HttpGet]
    public IActionResult Create()
    {
        PopulateCategories();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            PopulateCategories();
            return View(movie);
        }

        _context.Movies.Add(movie);
        _context.SaveChanges();

        return View("Confirmation", movie);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.SingleOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
            return NotFound();
        }

        PopulateCategories();
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            PopulateCategories();
            return View(movie);
        }

        _context.Movies.Update(movie);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies.SingleOrDefault(m => m.MovieId == id);

        if (movie == null)
        {
            return NotFound();
        }

        ViewBag.CategoryNameById = _context.Categories
            .ToDictionary(c => c.CategoryId, c => c.CategoryName);

        return View(movie);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int movieId)
    {
        var movieToDelete = _context.Movies.SingleOrDefault(m => m.MovieId == movieId);

        if (movieToDelete == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movieToDelete);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    private void PopulateCategories()
    {
        var categories = _context.Categories
            .OrderBy(c => c.CategoryName)
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            })
            .ToList();

        ViewBag.Categories = categories;
    }
}
