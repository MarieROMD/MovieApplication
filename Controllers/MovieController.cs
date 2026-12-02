using Microsoft.AspNetCore.Mvc;
using MovieApplication.Models;
using MovieApplication.Data;
using MovieApplication.Services;

namespace MovieApplication.Controllers
{
    public class MovieController : Controller
    {
        //private readonly ApplicationDbContext _db;
        // public MovieController(ApplicationDbContext db)
        //{
        // _db = db;
        // }

        private readonly IMovieService _movieService;
        public MovieController(IMovieService movieService)

        {

            _movieService = movieService;
        }
        /* public  IActionResult ActionMovies()

          {
              var movies = _movieService.GetAvailableActionMovies();
              return View(movies);
          }
        */

        [HttpGet]
        public IActionResult Add()
        {
            return View();

        }

        [HttpPost]
        public IActionResult Save(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                return View("Add", movie);
            }
            _movieService.Add(movie);
            return RedirectToAction("Add");
        }

        }





    }


