using HospitalApi.Models.DTOs;

namespace HospitalApi.Services.Interfaces;

public interface ICitaService
{
    List<CitaResponseDTO> ObtenerTodos();
    CitaResponseDTO? ObtenerPorId(int id);
    List<CitaResponseDTO> ObtenerPorMedico(int medicoId);
    List<CitaResponseDTO> ObtenerPorPaciente(int pacienteId);
    CitaResponseDTO Agregar(CitaCreateDTO dto);
    CitaResponseDTO? CambiarEstado(int id, string estado);
}