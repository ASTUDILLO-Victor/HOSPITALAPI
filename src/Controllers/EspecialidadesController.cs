using Microsoft.AspNetCore.Mvc;
using HospitalApi.Models.DTOs;
using HospitalApi.Services.Interfaces;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EspecialidadesController : ControllerBase
{
    private readonly IEspecialidadService _service;

    public EspecialidadesController(IEspecialidadService service)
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
        var especialidad = _service.ObtenerPorId(id);
        if (especialidad == null)
            return NotFound($"No existe especialidad con Id {id}");
        return Ok(especialidad);
    }

    [HttpPost]
    public IActionResult Agregar([FromBody] EspecialidadCreateDTO dto)
    {
        try
        {
            var creada = _service.Agregar(dto);
            return Created($"/api/especialidades/{creada.Id}", creada);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, [FromBody] EspecialidadCreateDTO dto)
    {
        try
        {
            var actualizada = _service.Actualizar(id, dto);
            if (actualizada == null)
                return NotFound($"No existe especialidad con Id {id}");
            return Ok(actualizada);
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
                return NotFound($"No existe especialidad con Id {id}");
            return Ok("Especialidad eliminada");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}