using HospitalApi.Models.Entities;
namespace HospitalApi.Repositories.Interfaces;
public interface ICitasRepository
{
    List<Cita> ObtenerTodos();
    Cita? ObtenerPorId(int id);
    List<Cita> ObtenerPorMedico(int id);
    List<Cita> ObtenerPorPaciente(int id);
    Cita Agregar(Cita cita);
    Cita Actualizar(Cita cita);
}