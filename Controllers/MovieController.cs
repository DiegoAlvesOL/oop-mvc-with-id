using Microsoft.AspNetCore.Mvc;
using oop_mvc_with_id.Data;
using oop_mvc_with_id.Models;

namespace oop_mvc_with_id.Controllers;

public class MovieController : Controller
{
    public readonly ApplicationDbContext _context;

    public MovieController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public IActionResult Index()
    {
        var movies = _context.Movies.ToList();
        return View(movies);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(movie);
    }
    
}