using HospitalApi.Models.DTOs;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Services;

public class EspecialidadService : IEspecialidadService
{
    private readonly IEspecialidadesRepository _repository;

    public EspecialidadService(IEspecialidadesRepository repository)
    {
        _repository = repository;
    }

    public List<EspecialidadResponseDTO> ObtenerTodos()
    {
        return _repository.ObtenerTodos()
            .Select(e => new EspecialidadResponseDTO
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Descripcion = e.Descripcion,
                TotalMedicos = e.Medicos.Count
            }).ToList();
    }

    public EspecialidadResponseDTO? ObtenerPorId(int id)
    {
        var especialidad = _repository.ObtenerPorId(id);
        if (especialidad == null) return null;

        return new EspecialidadResponseDTO
        {
            Id = especialidad.Id,
            Nombre = especialidad.Nombre,
            Descripcion = especialidad.Descripcion,
            TotalMedicos = especialidad.Medicos.Count
        };
    }

    public EspecialidadResponseDTO Agregar(EspecialidadCreateDTO dto)
    {
        if (string.IsNullOrEmpty(dto.Nombre))
            throw new Exception("El nombre no puede estar vacío");

        var especialidad = new Especialidad
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion
        };

        var creada = _repository.Agregar(especialidad);

        return new EspecialidadResponseDTO
        {
            Id = creada.Id,
            Nombre = creada.Nombre,
            Descripcion = creada.Descripcion,
            TotalMedicos = 0
        };
    }

    public EspecialidadResponseDTO? Actualizar(int id, EspecialidadCreateDTO dto)
    {
        var especialidad = _repository.ObtenerPorId(id);
        if (especialidad == null) return null;

        especialidad.Nombre = dto.Nombre;
        especialidad.Descripcion = dto.Descripcion;

        var actualizada = _repository.Actualizar(especialidad);

        return new EspecialidadResponseDTO
        {
            Id = actualizada.Id,
            Nombre = actualizada.Nombre,
            Descripcion = actualizada.Descripcion,
            TotalMedicos = actualizada.Medicos.Count
        };
    }

    public bool Eliminar(int id)
    {
        var especialidad = _repository.ObtenerPorId(id);
        if (especialidad == null) return false;

        if (especialidad.Medicos.Count > 0)
            throw new Exception("No se puede eliminar una especialidad que tiene médicos");

        _repository.Eliminar(especialidad);
        return true;
    }
}