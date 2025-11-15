using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Api.DTOs;
using VetClinic.Data;
using VetClinic.Models;

namespace VetClinic.Api.Controllers;

[Route("api/vetdoctors")]
[ApiController]
public class VetDoctorsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public VetDoctorsController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VetDoctorDto>>> GetAll()
    {
        var dto = await _db.VetDoctors
                           .Select(d => new VetDoctorDto
                           { Id = d.Id, Name = d.Name, Specialty = d.Specialty })
                           .ToListAsync();
        return Ok(dto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VetDoctorDto>> GetById(int id)
    {
        var dto = await _db.VetDoctors
                           .Include(d => d.Pets)
                           .Where(d => d.Id == id)
                           .Select(d => new VetDoctorDto
                           {
                               Id = d.Id,
                               Name = d.Name,
                               Specialty = d.Specialty,
                               Pets = d.Pets.Select(p => new PetDto
                               {
                                   Id = p.Id,
                                   Name = p.Name,
                                   Species = p.Species,
                                   MicrochipId = p.MicrochipId,
                                   VetDoctorId = p.VetDoctorId
                               }).ToList()
                           })
                           .FirstOrDefaultAsync();

        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<VetDoctorDto>> Create(VetDoctorCreateDto dto)
    {
        var entity = new VetDoctor { Name = dto.Name, Specialty = dto.Specialty };
        _db.VetDoctors.Add(entity);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            new VetDoctorDto { Id = entity.Id, Name = entity.Name, Specialty = entity.Specialty });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, VetDoctorCreateDto dto)
    {
        var existing = await _db.VetDoctors.FindAsync(id);
        if (existing == null) return NotFound();
        existing.Name = dto.Name;
        existing.Specialty = dto.Specialty;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.VetDoctors.FindAsync(id);
        if (existing == null) return NotFound();
        _db.VetDoctors.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}