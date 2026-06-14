using Microsoft.EntityFrameworkCore;
using HospitalApi.Data;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;

namespace HospitalApi.Repositories;

public class MedicoRepository : IMedicoRepository
{
    private readonly AppDbContext _context;

    public MedicoRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Medico> ObtenerTodos()
    {
        return _context.Medicos
            .Include(m => m.Especialidad)
            .Include(m => m.Citas)
            .ToList();
    }

    public Medico? ObtenerPorId(int id)
    {
        return _context.Medicos
            .Include(m => m.Especialidad)
            .Include(m => m.Citas)
            .FirstOrDefault(m => m.Id == id);
    }

    public List<Medico> ObtenerPorEspecialidad(int especialidadId)
    {
        return _context.Medicos
            .Include(m => m.Especialidad)
            .Where(m => m.EspecialidadId == especialidadId)
            .ToList();
    }

    public Medico Agregar(Medico medico)
    {
        _context.Medicos.Add(medico);
        _context.SaveChanges();
        return medico;
    }

    public Medico Actualizar(Medico medico)
    {
        _context.Medicos.Update(medico);
        _context.SaveChanges();
        return medico;
    }

    public void Eliminar(Medico medico)
    {
        _context.Medicos.Remove(medico);
        _context.SaveChanges();
    }
}