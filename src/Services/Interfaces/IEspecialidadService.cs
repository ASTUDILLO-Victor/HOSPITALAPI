using HospitalApi.Models.DTOs;

namespace HospitalApi.Services.Interfaces;

public interface IEspecialidadService
{
    List<EspecialidadResponseDTO> ObtenerTodos();
    EspecialidadResponseDTO? ObtenerPorId(int id);
    EspecialidadResponseDTO Agregar(EspecialidadCreateDTO dto);
    EspecialidadResponseDTO? Actualizar(int id, EspecialidadCreateDTO dto);
    bool Eliminar(int id);
}
