using Microsoft.AspNetCore.Mvc;

namespace _3DWebWindow.Controllers
{
    public class AuthController : Controller
    {


            [HttpGet]
            public IActionResult Login() => View();

            [HttpPost]
            public IActionResult Login(string username, string password)
            {
                if (username == "admin" && password == "Admin123")
                {
                    HttpContext.Session.SetString("IsLoggedIn", "true");
                    HttpContext.Session.SetString("Username", username);
                    return RedirectToAction("Index", "ItemCategory");
                }

                ViewBag.Error = "Invalid Username or Password!";
                return View();
            }

            public IActionResult Logout()
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }
        }
    }

