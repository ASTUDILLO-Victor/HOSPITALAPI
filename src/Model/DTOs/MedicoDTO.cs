namespace HospitalApi.Models.DTOs;

public class MedicoCreateDTO
{
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public int EspecialidadId { get; set; }
}

public class MedicoResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string EspecialidadNombre { get; set; } = "";
}