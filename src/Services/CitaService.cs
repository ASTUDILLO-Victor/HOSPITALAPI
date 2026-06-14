using HospitalApi.Models.DTOs;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Services;

public class CitaService : ICitaService
{
    private readonly ICitasRepository _repository;
    private readonly IMedicoRepository _medicoRepository;
    private readonly IPacienteRepository _pacienteRepository;

    public CitaService(
        ICitasRepository repository,
        IMedicoRepository medicoRepository,
        IPacienteRepository pacienteRepository)
    {
        _repository = repository;
        _medicoRepository = medicoRepository;
        _pacienteRepository = pacienteRepository;
    }

    public List<CitaResponseDTO> ObtenerTodos()
    {
        return _repository.ObtenerTodos()
            .Select(MapearCita).ToList();
    }

    public CitaResponseDTO? ObtenerPorId(int id)
    {
        var cita = _repository.ObtenerPorId(id);
        if (cita == null) return null;
        return MapearCita(cita);
    }

    public List<CitaResponseDTO> ObtenerPorMedico(int medicoId)
    {
        return _repository.ObtenerPorMedico(medicoId)
            .Select(MapearCita).ToList();
    }

    public List<CitaResponseDTO> ObtenerPorPaciente(int pacienteId)
    {
        return _repository.ObtenerPorPaciente(pacienteId)
            .Select(MapearCita).ToList();
    }

    public CitaResponseDTO Agregar(CitaCreateDTO dto)
    {
        // Validar fecha en el pasado
        if (dto.Fecha < DateTime.Now)
            throw new Exception("No se puede crear una cita en el pasado");

        // Validar que el médico existe
        var medico = _medicoRepository.ObtenerPorId(dto.MedicoId);
        if (medico == null)
            throw new Exception($"No existe médico con Id {dto.MedicoId}");

        // Validar que el paciente existe
        var paciente = _pacienteRepository.ObtenerPorId(dto.PacienteId);
        if (paciente == null)
            throw new Exception($"No existe paciente con Id {dto.PacienteId}");

        // Validar médico ocupado en esa fecha
        bool medicoOcupado = _repository.ObtenerPorMedico(dto.MedicoId)
            .Any(c => c.Fecha == dto.Fecha && c.Estado == "Programada");
        if (medicoOcupado)
            throw new Exception("El médico ya tiene una cita programada en esa fecha y hora");

        var cita = new Cita
        {
            Fecha = dto.Fecha,
            Motivo = dto.Motivo,
            MedicoId = dto.MedicoId,
            PacienteId = dto.PacienteId
        };

        _repository.Agregar(cita);

        // Recargar con Include para tener Medico y Paciente
        var creada = _repository.ObtenerPorId(cita.Id)!;
        return MapearCita(creada);
    }

    public CitaResponseDTO? CambiarEstado(int id, string estado)
    {
        var cita = _repository.ObtenerPorId(id);
        if (cita == null) return null;

        var estadosValidos = new[] { "Programada", "Completada", "Cancelada" };
        if (!estadosValidos.Contains(estado))
            throw new Exception($"Estado inválido. Estados válidos: {string.Join(", ", estadosValidos)}");

        cita.Estado = estado;
        _repository.Actualizar(cita);
        return MapearCita(cita);
    }

    private CitaResponseDTO MapearCita(Cita cita)
    {
        return new CitaResponseDTO
        {
            Id = cita.Id,
            Fecha = cita.Fecha,
            Motivo = cita.Motivo,
            Estado = cita.Estado,
            MedicoNombre = cita.Medico?.Nombre ?? "",
            PacienteNombre = cita.Paciente?.Nombre ?? ""
        };
    }
}