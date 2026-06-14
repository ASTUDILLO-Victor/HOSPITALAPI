using Microsoft.AspNetCore.Mvc;
using HospitalApi.Models.DTOs;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicosController : ControllerBase
{
    private readonly IMedicoService _service;

    public MedicosController(IMedicoService service)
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
        var medico = _service.ObtenerPorId(id);
        if (medico == null)
            return NotFound($"No existe médico con Id {id}");
        return Ok(medico);
    }

    [HttpGet("especialidad/{especialidadId}")]
    public IActionResult GetPorEspecialidad(int especialidadId)
    {
        var medicos = _service.ObtenerPorEspecialidad(especialidadId);
        if (medicos.Count == 0)
            return NotFound($"No hay médicos en la especialidad {especialidadId}");
        return Ok(medicos);
    }

    [HttpPost]
    public IActionResult Agregar([FromBody] MedicoCreateDTO dto)
    {
        try
        {
            var creado = _service.Agregar(dto);
            return Created($"/api/medicos/{creado.Id}", creado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, [FromBody] MedicoCreateDTO dto)
    {
        try
        {
            var actualizado = _service.Actualizar(id, dto);
            if (actualizado == null)
                return NotFound($"No existe médico con Id {id}");
            return Ok(actualizado);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        try
        {
            bool eliminado = _service.Eliminar(id);
            if (!eliminado)
                return NotFound($"No existe médico con Id {id}");
            return Ok("Médico eliminado");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}