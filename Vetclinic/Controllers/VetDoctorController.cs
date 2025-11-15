// VetDoctorController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Controllers;

public class VetDoctorController : Controller
{
    private readonly ApplicationDbContext _db;
    public VetDoctorController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await _db.VetDoctors.ToListAsync());

    public IActionResult Create() => View();
    [HttpPost]
    public async Task<IActionResult> Create(VetDoctor doc)
    {
        if (ModelState.IsValid)
        {
            _db.VetDoctors.Add(doc);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(doc);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var doc = await _db.VetDoctors.FindAsync(id);
        return doc == null ? NotFound() : View(doc);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(VetDoctor doc)
    {
        if (ModelState.IsValid)
        {
            _db.Update(doc);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(doc);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var doc = await _db.VetDoctors.FindAsync(id);
        return doc == null ? NotFound() : View(doc);
    }

    // POST perform delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doc = await _db.VetDoctors.FindAsync(id);
        if (doc != null) _db.VetDoctors.Remove(doc);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}