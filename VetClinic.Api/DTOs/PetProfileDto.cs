namespace VetClinic.Api.DTOs;

public class PetProfileDto
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string VetNotes { get; set; } = string.Empty;
}