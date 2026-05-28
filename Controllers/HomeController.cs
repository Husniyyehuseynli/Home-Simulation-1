using Home_Simulation_1.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameLuxBPA101.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _db.Employees
                .Include(e => e.Position)
                .Where(e => !e.IsDeleted)
                .ToListAsync();

            return View(employees);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _db.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return NotFound();

            return View(employee);
        }
    }
}