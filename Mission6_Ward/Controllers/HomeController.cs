using Microsoft.AspNetCore.Mvc;
using Mission6_Ward.Models;
namespace Mission6_Ward.Controllers;

public class HomeController : Controller
{
    private MovieFormContext _context; //set variable
    
    public HomeController(MovieFormContext temp) 
    {
        _context = temp;
    }
    public IActionResult Index()
    {
        return View();
    }
    
    public IActionResult AboutJoel()
    {
        return View();
    }
    
    // get and post methods for the movie form 
    [HttpGet]
    public IActionResult MovieForm()
    {
        return View();
    }

    [HttpPost]
    public IActionResult MovieForm(Movie response)
    {
        _context.Movies.Add(response);
        _context.SaveChanges();
        
        return RedirectToAction("MovieForm");
    }

    
}