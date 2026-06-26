using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClinicAppointmentBookingWebsite.Models;
using ClinicAppointmentBookingWebsite.Data;
using Microsoft.AspNetCore.Authorization;


namespace ClinicAppointmentBookingWebsite.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DoctorAvailabilitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorAvailabilitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DoctorAvailabilities
        public async Task<IActionResult> Index()
        {
            var data = _context.DoctorAvailabilities
                .Include(d => d.Doctor);

            return View(await data.ToListAsync());
        }

        // GET: DoctorAvailabilities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var doctoravailability = await _context.DoctorAvailabilities
                .Include(d => d.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (doctoravailability == null)
                return NotFound();

            return View(doctoravailability);
        }

        // GET: DoctorAvailabilities/Create
        public IActionResult Create()
        {
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FullName");
            return View();
        }

        // POST: DoctorAvailabilities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DoctorId,DayOfWeek,StartTime,EndTime")] DoctorAvailability doctoravailability)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doctoravailability);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FullName", doctoravailability.DoctorId);
            return View(doctoravailability);
        }

        // GET: DoctorAvailabilities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var doctoravailability = await _context.DoctorAvailabilities.FindAsync(id);

            if (doctoravailability == null)
                return NotFound();

            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FullName", doctoravailability.DoctorId);

            return View(doctoravailability);
        }

        // POST: DoctorAvailabilities/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DoctorId,DayOfWeek,StartTime,EndTime")] DoctorAvailability doctoravailability)
        {
            if (id != doctoravailability.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(doctoravailability);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorAvailabilityExists(doctoravailability.Id))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["DoctorId"] = new SelectList(_context.Doctors, "Id", "FullName", doctoravailability.DoctorId);
            return View(doctoravailability);
        }

        // GET: DoctorAvailabilities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var doctoravailability = await _context.DoctorAvailabilities
                .Include(d => d.Doctor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (doctoravailability == null)
                return NotFound();

            return View(doctoravailability);
        }

        // POST: DoctorAvailabilities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctoravailability = await _context.DoctorAvailabilities.FindAsync(id);

            if (doctoravailability != null)
            {
                _context.DoctorAvailabilities.Remove(doctoravailability);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DoctorAvailabilityExists(int id)
        {
            return _context.DoctorAvailabilities.Any(e => e.Id == id);
        }
    }
}