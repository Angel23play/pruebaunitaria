using Microsoft.AspNetCore.Mvc;
using PrimeBeautyMVC.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
namespace PrimeBeautyMVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly PrimebeautyContext _context;

        public LoginController(PrimebeautyContext context)
        {
            _context = context;
        }

        // GET: /Login/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Login/Login
        [HttpPost]
        public async Task<IActionResult> Login(Usuario usuario)
        {
            if (string.IsNullOrEmpty(usuario.Email) || string.IsNullOrEmpty(usuario.Contrasena))
            {
                ViewBag.Error = "Debe ingresar usuario y contraseña.";
                return View(usuario);
            }

            var userInDb = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == usuario.Email && u.Contrasena == usuario.Contrasena);
            if (userInDb != null && userInDb.Tipo == "cliente")  // o "2" 
            {
                HttpContext.Session.SetString("UserType", userInDb.Tipo);
                TempData["Mensaje"] = $"Bienvenido {userInDb.Email}";
                return RedirectToAction("Index", "Home");
            }
            else if (userInDb != null && userInDb.Tipo == "admin")  // o "1"
            {
                HttpContext.Session.SetString("UserType", userInDb.Tipo);
                TempData["Mensaje"] = $"Bienvenido {userInDb.Email}";
                return RedirectToAction("Index", "Usuario");
            }
            else
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View(usuario);
            }

        }

        // Cerrar sesión
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Limpia toda la sesión
            TempData["Mensaje"] = "Sesión cerrada.";
            return RedirectToAction("Login", "Login");

        }
    }
}
