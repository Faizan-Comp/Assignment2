// ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using VetClinic.Models;

namespace VetClinic.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> o) : base(o) { }

    public DbSet<VetDoctor> VetDoctors => Set<VetDoctor>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<PetProfile> PetProfiles => Set<PetProfile>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<VetDoctor>().HasData(
            new VetDoctor { Id = 1, Name = "Dr. Smith", Specialty = "Cats" },
            new VetDoctor { Id = 2, Name = "Dr. Lee", Specialty = "Dogs" },
            new VetDoctor { Id = 3, Name = "Dr. Brown", Specialty = "Exotics" });

        b.Entity<Pet>().HasData(
            new Pet { Id = 1, MicrochipId = "MC001", Name = "Whiskers", Species = "Cat", VetDoctorId = 1 },
            new Pet { Id = 2, MicrochipId = "MC002", Name = "Rex", Species = "Dog", VetDoctorId = 2 },
            new Pet { Id = 3, MicrochipId = "MC003", Name = "Tweety", Species = "Bird", VetDoctorId = 3 },
            new Pet { Id = 4, MicrochipId = "MC004", Name = "Molly", Species = "Dog", VetDoctorId = 2 });

        b.Entity<PetProfile>().HasData(
            new PetProfile { Id = 1, PetId = 1, VetNotes = "Healthy adult cat. Vaccines up to date." },
            new PetProfile { Id = 2, PetId = 2, VetNotes = "Minor skin allergy. Prescribed antihistamines." },
            new PetProfile { Id = 3, PetId = 3, VetNotes = "Wings clipped. Calcium supplement recommended." },
            new PetProfile { Id = 4, PetId = 4, VetNotes = "Annual dental cleaning completed." });
    }
}