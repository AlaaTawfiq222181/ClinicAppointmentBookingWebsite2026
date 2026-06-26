using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAppointmentBookingWebsite.Models;
using ClinicAppointmentBookingWebsite.Data;


[Authorize(Roles = "Admin")]
public class SpecialtiesController : Controller
{
    
    private readonly ApplicationDbContext _context;

    public SpecialtiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Specialties
    public async Task<IActionResult> Index()
    {
        var data = await _context.Specialties
            .Include(s => s.Doctors)
            .ToListAsync();

        return View(data);
    }

    // GET: Specialties/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var specialty = await _context.Specialties
            .Include(s => s.Doctors)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (specialty == null)
            return NotFound();

        return View(specialty);
    }

    // GET: Specialties/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Specialties/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name")] Specialty specialty)
    {
        if (ModelState.IsValid)
        {
            _context.Add(specialty);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(specialty);
    }

    // GET: Specialties/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var specialty = await _context.Specialties.FindAsync(id);

        if (specialty == null)
            return NotFound();

        return View(specialty);
    }

    // POST: Specialties/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Specialty specialty)
    {
        if (id != specialty.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(specialty);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SpecialtyExists(specialty.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(specialty);
    }

    // GET: Specialties/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var specialty = await _context.Specialties
            .FirstOrDefaultAsync(s => s.Id == id);

        if (specialty == null)
            return NotFound();

        return View(specialty);
    }

    // POST: Specialties/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var specialty = await _context.Specialties.FindAsync(id);

        if (specialty != null)
        {
            _context.Specialties.Remove(specialty);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool SpecialtyExists(int id)
    {
        return _context.Specialties.Any(e => e.Id == id);
    }
}