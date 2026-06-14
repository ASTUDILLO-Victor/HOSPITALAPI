using HospitalApi.Models.DTOs;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Services;

public class MedicoService : IMedicoService
{
    private readonly IMedicoRepository _repository;
    private readonly IEspecialidadesRepository _especialidadRepository;

    public MedicoService(IMedicoRepository repository, IEspecialidadesRepository especialidadRepository)
    {
        _repository = repository;
        _especialidadRepository = especialidadRepository;
    }

    public List<MedicoResponseDTO> ObtenerTodos()
    {
        return _repository.ObtenerTodos()
            .Select(m => new MedicoResponseDTO
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Email = m.Email,
                Telefono = m.Telefono,
                EspecialidadNombre = m.Especialidad?.Nombre ?? "Sin especialidad"
            }).ToList();
    }

    public MedicoResponseDTO? ObtenerPorId(int id)
    {
        var medico = _repository.ObtenerPorId(id);
        if (medico == null) return null;

        return new MedicoResponseDTO
        {
            Id = medico.Id,
            Nombre = medico.Nombre,
            Email = medico.Email,
            Telefono = medico.Telefono,
            EspecialidadNombre = medico.Especialidad?.Nombre ?? "Sin especialidad"
        };
    }

    public List<MedicoResponseDTO> ObtenerPorEspecialidad(int especialidadId)
    {
        return _repository.ObtenerPorEspecialidad(especialidadId)
            .Select(m => new MedicoResponseDTO
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Email = m.Email,
                Telefono = m.Telefono,
                EspecialidadNombre = m.Especialidad?.Nombre ?? "Sin especialidad"
            }).ToList();
    }

    public MedicoResponseDTO Agregar(MedicoCreateDTO dto)
    {
        if (string.IsNullOrEmpty(dto.Nombre))
            throw new Exception("El nombre no puede estar vacío");

        var especialidad = _especialidadRepository.ObtenerPorId(dto.EspecialidadId);
        if (especialidad == null)
            throw new Exception($"No existe especialidad con Id {dto.EspecialidadId}");

        var medico = new Medico
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            Telefono = dto.Telefono,
            EspecialidadId = dto.EspecialidadId
        };

        var creado = _repository.Agregar(medico);

        return new MedicoResponseDTO
        {
            Id = creado.Id,
            Nombre = creado.Nombre,
            Email = creado.Email,
            Telefono = creado.Telefono,
            EspecialidadNombre = especialidad.Nombre
        };
    }

    public MedicoResponseDTO? Actualizar(int id, MedicoCreateDTO dto)
    {
        var medico = _repository.ObtenerPorId(id);
        if (medico == null) return null;

        var especialidad = _especialidadRepository.ObtenerPorId(dto.EspecialidadId);
        if (especialidad == null)
            throw new Exception($"No existe especialidad con Id {dto.EspecialidadId}");

        medico.Nombre = dto.Nombre;
        medico.Email = dto.Email;
        medico.Telefono = dto.Telefono;
        medico.EspecialidadId = dto.EspecialidadId;

        var actualizado = _repository.Actualizar(medico);

        return new MedicoResponseDTO
        {
            Id = actualizado.Id,
            Nombre = actualizado.Nombre,
            Email = actualizado.Email,
            Telefono = actualizado.Telefono,
            EspecialidadNombre = especialidad.Nombre
        };
    }

    public bool Eliminar(int id)
    {
        var medico = _repository.ObtenerPorId(id);
        if (medico == null) return false;

        bool tieneCitasProgramadas = medico.Citas.Any(c => c.Estado == "Programada");
        if (tieneCitasProgramadas)
            throw new Exception("No se puede eliminar un médico con citas programadas");

        _repository.Eliminar(medico);
        return true;
    }
}