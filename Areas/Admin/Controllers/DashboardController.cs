using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;



    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
