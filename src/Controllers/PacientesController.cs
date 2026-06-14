using Microsoft.AspNetCore.Mvc;
using HospitalApi.Models.DTOs;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly IPacienteService _service;

    public PacientesController(IPacienteService service)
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
        var paciente = _service.ObtenerPorId(id);
        if (paciente == null)
            return NotFound($"No existe paciente con Id {id}");
        return Ok(paciente);
    }

    [HttpPost]
    public IActionResult Agregar([FromBody] PacienteCreateDTO dto)
    {
        try
        {
            var creado = _service.Agregar(dto);
            return Created($"/api/pacientes/{creado.Id}", creado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}