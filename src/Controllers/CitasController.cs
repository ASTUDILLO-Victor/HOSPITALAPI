using Microsoft.AspNetCore.Mvc;
using HospitalApi.Models.DTOs;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitasController : ControllerBase
{
    private readonly ICitaService _service;

    public CitasController(ICitaService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetTodos()
    {
        return Ok(_service.ObtenerTodos());
    }

    [HttpGet("{id}")]
    public IActionResult GetPorId(int id)
    {
        var cita = _service.ObtenerPorId(id);
        if (cita == null)
            return NotFound($"No existe cita con Id {id}");
        return Ok(cita);
    }

    [HttpGet("medico/{medicoId}")]
    public IActionResult GetPorMedico(int medicoId)
    {
        var citas = _service.ObtenerPorMedico(medicoId);
        if (citas.Count == 0)
            return NotFound($"No hay citas para el médico {medicoId}");
        return Ok(citas);
    }

    [HttpGet("paciente/{pacienteId}")]
    public IActionResult GetPorPaciente(int pacienteId)
    {
        var citas = _service.ObtenerPorPaciente(pacienteId);
        if (citas.Count == 0)
            return NotFound($"No hay citas para el paciente {pacienteId}");
        return Ok(citas);
    }

    [HttpPost]
    public IActionResult Agregar([FromBody] CitaCreateDTO dto)
    {
        try
        {
            var creada = _service.Agregar(dto);
            return Created($"/api/citas/{creada.Id}", creada);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/estado")]
    public IActionResult CambiarEstado(int id, [FromBody] string estado)
    {
        try
        {
            var cita = _service.CambiarEstado(id, estado);
            if (cita == null)
                return NotFound($"No existe cita con Id {id}");
            return Ok(cita);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}