namespace VetClinic.Api.DTOs;

public class VetDoctorCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
}

public class PetCreateDto
{
    public string MicrochipId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public int VetDoctorId { get; set; }
}

public class PetProfileCreateDto
{
    public int PetId { get; set; }
    public string VetNotes { get; set; } = string.Empty;
}