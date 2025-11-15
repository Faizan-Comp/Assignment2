using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.DTOs;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Api.Controllers;

[Route("api/pets")]
[ApiController]
public class PetsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public PetsController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PetDto>>> GetAll()
    {
        var pets = await _db.Pets
                            .Include(p => p.VetDoctor)
                            .Select(p => new PetDto
                            {
                                Id = p.Id,
                                Name = p.Name,
                                Species = p.Species,
                                MicrochipId = p.MicrochipId,
                                VetDoctorId = p.VetDoctorId,
                                VetDoctorName = p.VetDoctor.Name
                            })
                            .ToListAsync();
        return Ok(pets);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PetDto>> GetById(int id)
    {
        var dto = await _db.Pets
                           .Include(p => p.VetDoctor)
                           .Include(p => p.PetProfile)
                           .Where(p => p.Id == id)
                           .Select(p => new PetDto
                           {
                               Id = p.Id,
                               Name = p.Name,
                               Species = p.Species,
                               MicrochipId = p.MicrochipId,
                               VetDoctorId = p.VetDoctorId,
                               VetDoctorName = p.VetDoctor.Name,
                               Profile = p.PetProfile == null ? null : new PetProfileDto
                               {
                                   Id = p.PetProfile.Id,
                                   PetId = p.PetProfile.PetId,
                                   VetNotes = p.PetProfile.VetNotes
                               }
                           })
                           .FirstOrDefaultAsync();

        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<PetDto>> Create(PetCreateDto dto)
    {
        var entity = new Pet
        {
            Name = dto.Name,
            Species = dto.Species,
            MicrochipId = dto.MicrochipId,
            VetDoctorId = dto.VetDoctorId
        };
        _db.Pets.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            new PetDto { Id = entity.Id, Name = entity.Name, Species = entity.Species, MicrochipId = entity.MicrochipId, VetDoctorId = entity.VetDoctorId });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PetCreateDto dto)
    {
        var existing = await _db.Pets.FindAsync(id);
        if (existing == null) return NotFound();
        existing.Name = dto.Name;
        existing.Species = dto.Species;
        existing.MicrochipId = dto.MicrochipId;
        existing.VetDoctorId = dto.VetDoctorId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.Pets.FindAsync(id);
        if (existing == null) return NotFound();
        _db.Pets.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}