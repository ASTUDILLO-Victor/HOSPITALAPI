using Microsoft.EntityFrameworkCore;
using HospitalApi.Data;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;

namespace HospitalApi.Repositories;

public class CitaRepository : ICitasRepository
{
    private readonly AppDbContext _context;

    public CitaRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Cita> ObtenerTodos()
    {
        return _context.Citas
            .Include(c => c.Medico)
            .Include(c => c.Paciente)
            .ToList();
    }

    public Cita? ObtenerPorId(int id)
    {
        return _context.Citas
            .Include(c => c.Medico)
            .Include(c => c.Paciente)
            .FirstOrDefault(c => c.Id == id);
    }

    public List<Cita> ObtenerPorMedico(int medicoId)
    {
        return _context.Citas
            .Include(c => c.Medico)
            .Include(c => c.Paciente)
            .Where(c => c.MedicoId == medicoId)
            .ToList();
    }

    public List<Cita> ObtenerPorPaciente(int pacienteId)
    {
        return _context.Citas
            .Include(c => c.Medico)
            .Include(c => c.Paciente)
            .Where(c => c.PacienteId == pacienteId)
            .ToList();
    }

    public Cita Agregar(Cita cita)
    {
        _context.Citas.Add(cita);
        _context.SaveChanges();
        return cita;
    }

    public Cita Actualizar(Cita cita)
    {
        _context.Citas.Update(cita);
        _context.SaveChanges();
        return cita;
    }
}