using Microsoft.AspNetCore.Mvc;
using PrimeBeautyMVC.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PrimeBeautyMVC.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly PrimebeautyContext context;
        public EmpleadoController(PrimebeautyContext dbcontext)
        {
            context = dbcontext;
        }
        public async Task<IActionResult> Index()
        {
            var Empleados = await context.Empleados.ToListAsync();
            return View(Empleados);
        }
    }
}




