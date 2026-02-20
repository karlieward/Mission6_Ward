using Microsoft.AspNetCore.Mvc;
using Mission6_Ward.Models;
using Microsoft.EntityFrameworkCore;

using System.Linq;

namespace Mission6_Ward.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieFormContext _context;

        public HomeController(MovieFormContext temp)
        {
            _context = temp;
        }

        // Home page
        public IActionResult Index()
        {
            return View();
        }

        // About Joel page
        public IActionResult AboutJoel()
        {
            return View();
        }

        // GET: blank form for a new movie
        [HttpGet]
        public IActionResult MovieForm()
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            return View();
        }

        // POST: create OR update movie (same view for both)
        [HttpPost]
        public IActionResult MovieForm(Movie response)
        {
            if (!ModelState.IsValid)
            {
                // show validation errors on the same form
                return View(response);
            }

            if (response.MovieId == 0)
            {
                // new movie
                _context.Movies.Add(response);
            }
            else
            {
                // existing movie
                _context.Movies.Update(response);
            }

            _context.SaveChanges();
            return RedirectToAction("MovieList");
        }

        // Show all movies in a list
        public IActionResult MovieList()
        {
            var movies = _context.Movies
                .Include(m => m.Category)      // <– this is required
                .OrderBy(x => x.Title)
                .ToList();

            return View(movies);
        }

        // GET: edit existing movie, reuse MovieForm view
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var recordToEdit = _context.Movies
                .Single(x => x.MovieId == id);

            ViewBag.Categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            return View("MovieForm", recordToEdit);
        }

        // GET: delete confirmation page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var recordToDelete = _context.Movies
                .Single(x => x.MovieId == id);

            return View(recordToDelete);
        }

        // POST: actually delete the movie
        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction("MovieList");
        }
    }
}
