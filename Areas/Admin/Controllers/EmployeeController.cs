using Home_Simulation_1.DAL;
using Home_Simulation_1.Entities;
using Home_Simulation_1.Utilities;
using Home_Simulation_1.ViewModels.Position;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Simulation_1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public EmployeeController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _db.Employees
                .Include(e => e.Position)
                .ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeVM vm)
        {
            ViewBag.Positions = await _db.Positions.ToListAsync();

            if (!ModelState.IsValid) return View(vm);

            Employee emp = new Employee
            {
                Name = vm.Name,
                Surname = vm.Surname,
                PositionId = vm.PositionId,
                ImageUrl = vm.ImageFile.SaveImage(_env, "uploads/employees")
            };

            await _db.Employees.AddAsync(emp);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _db.Employees.FindAsync(id);
            emp.IsDeleted = true;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var emp = await _db.Employees.FindAsync(id);
            emp.IsDeleted = false;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}