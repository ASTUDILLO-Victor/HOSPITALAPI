using HospitalApi.Models.Entities;
namespace HospitalApi.Repositories.Interfaces;
public interface IPacienteRepository
{
    List<Paciente> ObtenerTodos();
    Paciente? ObtenerPorId(int id);
    Paciente Agregar(Paciente categoria);

}