using Microsoft.AspNetCore.Mvc;
using MVCExample.Data;
using Microsoft.EntityFrameworkCore;

namespace MVCExample.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: doctors
        public async Task<IActionResult> Index()
        {
            return View(await _context.doctors.ToListAsync());
        }

        public Task<IActionResult> GetDoctorsByExperience()
        {
            return Task.FromResult<IActionResult>(View());
        }

        public async Task<IActionResult> GetDoctorsBySpeaciality()
        {
            return View(await _context.doctors.Where(e => e.Specialization == "Cardiology").ToListAsync());
        }


        // Create (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Create (POST)
        [HttpPost]
        public IActionResult Create(string Name, string Specialization)
        {
            Doctor d = new Doctor();
            d.Name = Name;
            d.Specialization = Specialization;
            _context.doctors.Add(d);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // Edit (GET)
        public IActionResult Edit(int Id)
        {
            if (Id == 0)
                return NotFound();

            Doctor d = _context.doctors.Find(Id);
            return View(d);
        }

        // Edit (POST)
        [HttpPost]
        public IActionResult Edit(Doctor d)
        {
            _context.doctors.Update(d);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // Delete (GET)
        public IActionResult Delete(int Id)
        {
            return View(_context.doctors.Find(Id));
        }

        // Delete (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteMethod(int Id)
        {
            _context.doctors.Remove(_context.doctors.Find(Id));
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
