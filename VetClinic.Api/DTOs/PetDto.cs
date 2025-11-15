namespace VetClinic.Api.DTOs;

public class PetDto
{
    public int Id { get; set; }
    public string MicrochipId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public int VetDoctorId { get; set; }
    public string VetDoctorName { get; set; } = string.Empty;
    public PetProfileDto? Profile { get; set; }
}