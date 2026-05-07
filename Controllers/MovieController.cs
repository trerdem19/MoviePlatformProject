using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviePlatformProject.Models;

namespace MoviePlatformProject.Controllers {
    public class MovieController : Controller {
        private readonly AppDbContext _context;
        public MovieController(AppDbContext context) { _context = context; }

        private string CurrentUser => HttpContext.Session.GetString("User");

        public IActionResult Index() {
            if(CurrentUser == null) return RedirectToAction("Login", "Auth");
            var movies = _context.Movies.Include(m => m.Reviews).ToList();
            return View(movies);
        }

        public IActionResult Details(int id) {
            if(CurrentUser == null) return RedirectToAction("Login", "Auth");
            var movie = _context.Movies.Include(m => m.Reviews).FirstOrDefault(m => m.Id == id);
            if(movie == null) return NotFound();
            
            ViewBag.IsFavorite = _context.Favorites.Any(f => f.MovieId == id && f.Username == CurrentUser);
            return View(movie);
        }

        [HttpPost] public IActionResult AddReview(int movieId, int rating, string comment) {
            if(CurrentUser != null && rating > 0 && rating <= 5) {
                _context.Reviews.Add(new Review { MovieId = movieId, Rating = rating, Comment = comment, Username = CurrentUser });
                _context.SaveChanges();
            }
            return RedirectToAction("Details", new { id = movieId });
        }

        public IActionResult ToggleFavorite(int movieId) {
            if(CurrentUser == null) return RedirectToAction("Login", "Auth");
            
            var existingFav = _context.Favorites.FirstOrDefault(f => f.MovieId == movieId && f.Username == CurrentUser);
            if(existingFav != null) {
                _context.Favorites.Remove(existingFav);
            } else {
                _context.Favorites.Add(new Favorite { MovieId = movieId, Username = CurrentUser });
            }
            _context.SaveChanges();
            return RedirectToAction("Details", new { id = movieId });
        }

        public IActionResult MyFavorites() {
            if(CurrentUser == null) return RedirectToAction("Login", "Auth");
            var favs = _context.Favorites.Include(f => f.Movie).Where(f => f.Username == CurrentUser).Select(f => f.Movie).ToList();
            return View(favs);
        }
    }
}
