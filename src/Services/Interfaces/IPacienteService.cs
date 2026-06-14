using HospitalApi.Models.DTOs;

namespace HospitalApi.Services.Interfaces;

public interface IPacienteService
{
    List<PacienteResponseDTO> ObtenerTodos();
    PacienteResponseDTO? ObtenerPorId(int id);
    PacienteResponseDTO Agregar(PacienteCreateDTO dto);
}