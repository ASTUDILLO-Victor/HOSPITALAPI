namespace HospitalApi.Models.DTOs;

public class EspecialidadCreateDTO
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
}

public class EspecialidadResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int TotalMedicos { get; set; }
}