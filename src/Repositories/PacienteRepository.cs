using Microsoft.EntityFrameworkCore;
using HospitalApi.Data;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;

namespace HospitalApi.Repositories;

public class PacienteRepository : IPacienteRepository
{
    private readonly AppDbContext _context;

    public PacienteRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Paciente> ObtenerTodos()
    {
        return _context.Pacientes
            .Include(p => p.Citas)
            .ToList();
    }

    public Paciente? ObtenerPorId(int id)
    {
        return _context.Pacientes
            .Include(p => p.Citas)
            .FirstOrDefault(p => p.Id == id);
    }

    public Paciente Agregar(Paciente paciente)
    {
        _context.Pacientes.Add(paciente);
        _context.SaveChanges();
        return paciente;
    }
}