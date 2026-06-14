namespace HospitalApi.Models.DTOs;

public class PacienteCreateDTO
{
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
}

public class PacienteResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public int TotalCitas { get; set; }
}