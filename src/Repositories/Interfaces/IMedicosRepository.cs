using HospitalApi.Models.Entities;
namespace HospitalApi.Repositories.Interfaces;
public interface IMedicoRepository
{
    List<Medico> ObtenerTodos();
    Medico? ObtenerPorId(int id);
    List<Medico> ObtenerPorEspecialidad(int id);
    Medico Agregar(Medico categoria);
    Medico Actualizar(Medico categoria);
    void Eliminar(Medico categoria);
}