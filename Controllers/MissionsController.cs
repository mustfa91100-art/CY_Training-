using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CY_Training.Models;
using CY_Training.Data;

namespace CY_Training.Controllers
{
    public class MissionsController : Controller
    {
        private readonly AppDbContext _context;

        public MissionsController(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            var missions = await _context.Missions.ToListAsync();
            return View(missions);
        }

      
        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Mission mission)
        {
            if (ModelState.IsValid)
            {
                mission.CreatedAt = DateTime.Now;
                _context.Add(mission);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(mission);
        }

       
        [HttpGet]
        public async Task<IActionResult> Solve(int id)
        {
            var mission = await _context.Missions.FindAsync(id);
            if (mission == null)
            {
                return NotFound();
            }
            return View(mission);
        }

       
        [HttpPost]
        public async Task<IActionResult> Solve(int id, string submittedFlag)
        {
            var mission = await _context.Missions.FindAsync(id);
            if (mission == null)
            {
                return NotFound();
            }

            string correctFlag = "CYBER{HACKED}";

            if (!string.IsNullOrEmpty(submittedFlag) && submittedFlag.Trim() == correctFlag)
            {
                ViewBag.Success = true;
                ViewBag.Message = $"MISSION ACCOMPLISHED! +{mission.Points} PTS GRANTED.";
            }
            else
            {
                ViewBag.Success = false;
                ViewBag.Message = "ACCESS DENIED: INVALID FLAG SEQUENCE.";
            }

            return View(mission);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var mission = await _context.Missions.FindAsync(id);
            if (mission != null)
            {
                _context.Missions.Remove(mission);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Lab1()
        {
            return View();
        }

      
        public IActionResult Lab(int id)
        {
            
            ViewBag.LabId = id;
            return View($"Lab{id}");
        }
    }
}