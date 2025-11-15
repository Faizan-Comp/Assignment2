namespace VetClinic.Api.DTOs;

public class VetDoctorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public List<PetDto> Pets { get; set; } = new();
}