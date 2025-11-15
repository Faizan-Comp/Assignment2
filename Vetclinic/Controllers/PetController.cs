// PetController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Controllers;

public class PetController : Controller
{
    private readonly ApplicationDbContext _db;
    public PetController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.Pets.Include(p => p.VetDoctor).ToListAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.VetDoctorId = new SelectList(await _db.VetDoctors.ToListAsync(), "Id", "Name");
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(Pet pet)
    {
        if (ModelState.IsValid)
        {
            _db.Pets.Add(pet);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.VetDoctorId = new SelectList(await _db.VetDoctors.ToListAsync(), "Id", "Name", pet.VetDoctorId);
        return View(pet);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet == null) return NotFound();
        ViewBag.VetDoctorId = new SelectList(await _db.VetDoctors.ToListAsync(), "Id", "Name", pet.VetDoctorId);
        return View(pet);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(Pet pet)
    {
        if (ModelState.IsValid)
        {
            _db.Update(pet);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.VetDoctorId = new SelectList(await _db.VetDoctors.ToListAsync(), "Id", "Name", pet.VetDoctorId);
        return View(pet);
    }

    // GET confirm screen
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _db.Pets.Include(p => p.VetDoctor).FirstOrDefaultAsync(p => p.Id == id);
        return pet == null ? NotFound() : View(pet);
    }

    // POST perform delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pet = await _db.Pets.FindAsync(id);
        if (pet != null) _db.Pets.Remove(pet);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}