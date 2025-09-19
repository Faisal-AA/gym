using gym.Data;
using gym.Models;
using gym.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace gym.Controllers
{
    public class GymsController : Controller
    {
        private readonly AppDbContext _context;

        public GymsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string city, string managerName, string q)
        {
            var query = _context.Gyms.AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(g => g.City == city);

            if (!string.IsNullOrWhiteSpace(managerName))
                query = query.Where(g => g.ManagerName.Contains(managerName));

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(g =>
                    g.City.Contains(q) ||
                    g.LocationInfo.Contains(q) ||
                    g.Contact.Contains(q) ||
                    g.Email.Contains(q) ||
                    g.ManagerName.Contains(q));

            var vm = new GymFilterVM
            {
                City = city,
                ManagerName = managerName,
                Keyword = q,
                CityOptions = _context.Gyms
                                .Select(g => g.City)
                                .Distinct()
                                .OrderBy(c => c)
                                .Select(c => new SelectListItem { Value = c, Text = c })
                                .ToList(),
                Results = query.AsNoTracking().ToList()
            };

            return View(vm);
        }

        // API
        [HttpGet]
        public IActionResult GetAllGyms()
        {
            IEnumerable<Gym> gyms = _context.Gyms.ToList();
            return Ok(gyms);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Gym gym)
        {
            if (ModelState.IsValid)
            {
                _context.Gyms.Add(gym);
                _context.SaveChanges();
                TempData["Add"] = "Gym added successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["error"] = "Please correct the errors in the form.";
            return View(gym);
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var gym = _context.Gyms.Find(id);
            if (gym == null) return NotFound();
            return View(gym);
        }

        [HttpPost]
        public IActionResult Edit(Gym gym)
        {
            if (ModelState.IsValid)
            {
                _context.Gyms.Update(gym);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(gym);
        }

        // DELETE
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var gym = _context.Gyms.Find(id);
            if (gym == null) return NotFound();
            return View(gym);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var gym = _context.Gyms.Find(id);
            if (gym != null)
            {
                _context.Gyms.Remove(gym);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
