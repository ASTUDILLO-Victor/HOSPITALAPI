using HospitalApi.Models.DTOs;

namespace HospitalApi.Services.Interfaces;

public interface IMedicoService
{
    List<MedicoResponseDTO> ObtenerTodos();
    MedicoResponseDTO? ObtenerPorId(int id);
    List<MedicoResponseDTO> ObtenerPorEspecialidad(int especialidadId);
    MedicoResponseDTO Agregar(MedicoCreateDTO dto);
    MedicoResponseDTO? Actualizar(int id, MedicoCreateDTO dto);
    bool Eliminar(int id);
}