using Microsoft.EntityFrameworkCore;
using HospitalApi.Data;
using HospitalApi.Models.Entities;
using HospitalApi.Repositories.Interfaces;

namespace HospitalApi.Repositories;

public class EspecialidadRepository : IEspecialidadesRepository
{
    private readonly AppDbContext _context;

    public EspecialidadRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Especialidad> ObtenerTodos()
    {
        return _context.Especialidades
            .Include(c => c.Medicos)
            .ToList();
    }

    public Especialidad? ObtenerPorId(int id)
    {
        return _context.Especialidades
            .Include(c => c.Medicos)
            .FirstOrDefault(c => c.Id == id);
    }

    public Especialidad Agregar(Especialidad Especialidad)
    {
        _context.Especialidades.Add(Especialidad);
        _context.SaveChanges();
        return Especialidad;
    }

     public Especialidad Actualizar(Especialidad Especialidad)
    {
        _context.Especialidades.Update(Especialidad);
        _context.SaveChanges();
        return Especialidad;
    }

     public void Eliminar(Especialidad Especialidad)
    {
        _context.Especialidades.Remove(Especialidad);
        _context.SaveChanges();
    }
}