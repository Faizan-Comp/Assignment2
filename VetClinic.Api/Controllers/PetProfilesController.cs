using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.DTOs;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Api.Controllers;

[Route("api/petprofiles")]
[ApiController]
public class PetProfilesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public PetProfilesController(ApplicationDbContext db) => _db = db;

    [HttpGet("{petId}")]
    public async Task<ActionResult<PetProfileDto>> GetByPet(int petId)
    {
        var dto = await _db.PetProfiles
                           .Where(p => p.PetId == petId)
                           .Select(p => new PetProfileDto
                           {
                               Id = p.Id,
                               PetId = p.PetId,
                               VetNotes = p.VetNotes
                           })
                           .FirstOrDefaultAsync();

        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<PetProfileDto>> CreateOrReplace(PetProfileCreateDto dto)
    {
        var existing = await _db.PetProfiles
                                .FirstOrDefaultAsync(p => p.PetId == dto.PetId);

        if (existing != null)
        {
            existing.VetNotes = dto.VetNotes;
            await _db.SaveChangesAsync();
            return Ok(new PetProfileDto { Id = existing.Id, PetId = existing.PetId, VetNotes = existing.VetNotes });
        }

        var entity = new PetProfile { PetId = dto.PetId, VetNotes = dto.VetNotes };
        _db.PetProfiles.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetByPet), new { petId = entity.PetId },
            new PetProfileDto { Id = entity.Id, PetId = entity.PetId, VetNotes = entity.VetNotes });
    }

    // PetProfilesController  (Assignment 2 API)  -  EDIT ACTIONS
    [HttpPut("{petId}")]
    public async Task<IActionResult> Update(int petId, PetProfileCreateDto dto)
    {
        var existing = await _db.PetProfiles
                                .Include(p => p.Pet)   // <--  navigation loaded
                                .FirstOrDefaultAsync(p => p.PetId == petId);
        if (existing == null) return NotFound();

        existing.VetNotes = dto.VetNotes;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{petId}")]
    public async Task<IActionResult> Delete(int petId)
    {
        var existing = await _db.PetProfiles.FirstOrDefaultAsync(p => p.PetId == petId);
        if (existing == null) return NotFound();
        _db.PetProfiles.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}