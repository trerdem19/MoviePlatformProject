using Microsoft.AspNetCore.Mvc;
namespace MoviePlatformProject.Controllers {
    public class AuthController : Controller {
        [HttpGet] public IActionResult Login() => View();
        
        [HttpPost] public IActionResult Login(string username) {
            if(!string.IsNullOrEmpty(username)) {
                HttpContext.Session.SetString("User", username);
                return RedirectToAction("Index", "Movie");
            }
            return View();
        }
        
        public IActionResult Logout() {
            HttpContext.Session.Remove("User");
            return RedirectToAction("Login");
        }
    }
}
