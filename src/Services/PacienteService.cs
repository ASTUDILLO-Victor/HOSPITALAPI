using HospitalApi.Models.DTOs;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Services;

public class PacienteService : IPacienteService
{
    private readonly IPacienteRepository _repository;

    public PacienteService(IPacienteRepository repository)
    {
        _repository = repository;
    }

    public List<PacienteResponseDTO> ObtenerTodos()
    {
        return _repository.ObtenerTodos()
            .Select(p => new PacienteResponseDTO
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Email = p.Email,
                Telefono = p.Telefono,
                FechaNacimiento = p.FechaNacimiento,
                TotalCitas = p.Citas.Count
            }).ToList();
    }

    public PacienteResponseDTO? ObtenerPorId(int id)
    {
        var paciente = _repository.ObtenerPorId(id);
        if (paciente == null) return null;

        return new PacienteResponseDTO
        {
            Id = paciente.Id,
            Nombre = paciente.Nombre,
            Email = paciente.Email,
            Telefono = paciente.Telefono,
            FechaNacimiento = paciente.FechaNacimiento,
            TotalCitas = paciente.Citas.Count
        };
    }

    public PacienteResponseDTO Agregar(PacienteCreateDTO dto)
    {
        if (string.IsNullOrEmpty(dto.Nombre))
            throw new Exception("El nombre no puede estar vacío");

        var paciente = new Paciente
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            Telefono = dto.Telefono,
            FechaNacimiento = dto.FechaNacimiento
        };

        var creado = _repository.Agregar(paciente);

        return new PacienteResponseDTO
        {
            Id = creado.Id,
            Nombre = creado.Nombre,
            Email = creado.Email,
            Telefono = creado.Telefono,
            FechaNacimiento = creado.FechaNacimiento,
            TotalCitas = 0
        };
    }
}