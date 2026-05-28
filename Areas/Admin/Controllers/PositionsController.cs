
//using Home_Simulation_1.DAL;
//using Home_Simulation_1.Entities;
//using Home_Simulation_1.ViewModels.Position;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace Home_Simulation_1.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    public class PositionsController : Controller
//    {
//        private readonly AppDbContext _db;

//        public PositionsController(AppDbContext db)
//        {
//            _db = db;
//        }

//        public async Task<IActionResult> Index()
//        {
//            List<Position> positions = await _db.Positions.ToListAsync();
//            return View(positions);
//        }

//        public IActionResult Create()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create(CreatePositionVM positionVM)
//        {
//            if (!ModelState.IsValid) return View(positionVM);

//            Position position = new Position()
//            {
//                Name = positionVM.Name
//            };

//            await _db.Positions.AddAsync(position);
//            await _db.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }

//        [HttpPost]
//        public async Task<IActionResult> Delete(int? Id)
//        {
//            Position? position = await _db.Positions.FindAsync(Id);

//            if (position == null) return NotFound();



//            position.IsDeleted = true;

//            await _db.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }

//        public async Task<IActionResult> Update(int? Id)
//        {
//            Position? position = await _db.Positions.FindAsync(Id);

//            if (position == null) return NotFound();

//            UpdatePositionVM PositionVm = new UpdatePositionVM()
//            {
//                Id = position.Id,
//                Name = position.Name
//            };

//            return View(PositionVm);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Update(UpdatePositionVM positionVm)
//        {
//            Position oldPosition = await _db.Positions.FindAsync(positionVm.Id);

//            oldPosition.Name = positionVm.Name;

//            await _db.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }
//        [HttpPost]
//        public async Task<IActionResult> Restore(int? Id)
//        {
//            Position? position = await _db.Positions.FindAsync(Id);

//            if (position == null) return NotFound();

//            position.IsDeleted = false;

//            await _db.SaveChangesAsync();

//            return RedirectToAction(nameof(Index));
//        }
//    }
//}


using Home_Simulation_1.DAL;
using Home_Simulation_1.Entities;
using Home_Simulation_1.ViewModels.Position;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PositionController : Controller
{
    private readonly AppDbContext _db;

    public PositionController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
        => View(await _db.Positions.ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Position vm)
    {
        if (!ModelState.IsValid) return View(vm);

        await _db.Positions.AddAsync(vm);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var data = await _db.Positions.FindAsync(id);
        data.IsDeleted = true;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Restore(int id)
    {
        var data = await _db.Positions.FindAsync(id);
        data.IsDeleted = false;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var data = await _db.Positions.FindAsync(id);
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> Update(Position vm)
    {
        var data = await _db.Positions.FindAsync(vm.Id);
        data.Name = vm.Name;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}