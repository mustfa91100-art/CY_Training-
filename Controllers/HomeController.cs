using CY_Training.Data;
using CY_Training.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CY_Training.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
  
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
         
            var recentMissions = await _context.Missions
                                               .OrderByDescending(m => m.CreatedAt)
                                               .Take(3)
                                               .ToListAsync();

          
            return View(recentMissions);
        }
    }
}