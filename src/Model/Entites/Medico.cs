namespace HospitalApi.Models.Entities;

public class Medico
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public int EspecialidadId { get; set; }
    public Especialidad? Especialidad { get; set; }
    public List<Cita> Citas { get; set; } = new();
}