using HospitalApi.Models.Entities;
namespace HospitalApi.Repositories.Interfaces;
public interface IEspecialidadesRepository
{
    List<Especialidad> ObtenerTodos();
    Especialidad? ObtenerPorId(int id);
    Especialidad Agregar(Especialidad categoria);
    Especialidad Actualizar(Especialidad categoria);
    void Eliminar(Especialidad categoria);
}