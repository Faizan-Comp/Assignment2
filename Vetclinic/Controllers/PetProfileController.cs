// PetProfileController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Controllers;

public class PetProfileController : Controller
{
    private readonly ApplicationDbContext _db;
    public PetProfileController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int petId)
    {
        var profile = await _db.PetProfiles
                               .Include(p => p.Pet)
                               .FirstOrDefaultAsync(p => p.PetId == petId);
        if (profile == null) return RedirectToAction(nameof(Create), new { petId });
        return View(profile);
    }

    public async Task<IActionResult> Create(int petId)
    {
        var pet = await _db.Pets.FindAsync(petId);
        if (pet == null) return NotFound();
        return View(new PetProfile { PetId = petId });
    }
    [HttpPost]
    public async Task<IActionResult> Create(PetProfile model, IFormFile? txtFile)
    {
        if (txtFile != null && txtFile.Length > 0)
        {
            using var reader = new StreamReader(txtFile.OpenReadStream());
            model.VetNotes = await reader.ReadToEndAsync();
        }
        if (string.IsNullOrWhiteSpace(model.VetNotes))
            ModelState.AddModelError("VetNotes", "Notes cannot be empty");

        if (ModelState.IsValid)
        {
            _db.PetProfiles.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { petId = model.PetId });
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var profile = await _db.PetProfiles
                               .Include(p => p.Pet)   // <--  navigation loaded
                               .FirstOrDefaultAsync(p => p.Id == id);
        return profile == null ? NotFound() : View(profile);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(PetProfile model, IFormFile? txtFile)
    {
        if (txtFile != null && txtFile.Length > 0)
        {
            using var reader = new StreamReader(txtFile.OpenReadStream());
            model.VetNotes = await reader.ReadToEndAsync();
        }

        if (ModelState.IsValid)
        {
            _db.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { petId = model.PetId });
        }
        return View(model);
    }
}