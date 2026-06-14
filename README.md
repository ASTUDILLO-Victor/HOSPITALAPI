# Sistema de Gestión de Hospital — Guía completa

## 1. Crear el proyecto

```bash
dotnet new webapi -n HospitalApi
cd HospitalApi
```

---

## 2. Instalar paquetes

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Swashbuckle.AspNetCore --version 10.2.1
```

---

## 3. Crear la base de datos

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 4. Comandos frecuentes

| Comando | Para qué sirve |
|---|---|
| `dotnet run` | Ejecutar la API |
| `dotnet ef migrations add Nombre` | Crear una migration |
| `dotnet ef database update` | Aplicar migrations |
| `dotnet ef migrations remove` | Deshacer última migration |
| `Ctrl+C` | Detener la API |

---

## 5. Estructura de carpetas

```
HospitalApi/
├── src/
│   ├── Controllers/
│   ├── Services/
│   │   └── Interfaces/
│   ├── Repositories/
│   │   └── Interfaces/
│   ├── Models/
│   │   ├── Entities/
│   │   └── DTOs/
│   └── Data/
├── Program.cs
└── HospitalApi.csproj
```

---

## 6. Program.cs

```csharp
using Microsoft.EntityFrameworkCore;
using HospitalApi.Data;
using HospitalApi.Repositories;
using HospitalApi.Repositories.Interfaces;
using HospitalApi.Services;
using HospitalApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=hospital.db"));

// Repositorios
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IMedicoRepository, MedicoRepository>();
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<ICitaRepository, CitaRepository>();

// Services
builder.Services.AddScoped<IEspecialidadService, EspecialidadService>();
builder.Services.AddScoped<IMedicoService, MedicoService>();
builder.Services.AddScoped<IPacienteService, PacienteService>();
builder.Services.AddScoped<ICitaService, CitaService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

---

## 7. Entidades

### Especialidad.cs
```csharp
namespace HospitalApi.Models.Entities;

public class Especialidad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public List<Medico> Medicos { get; set; } = new();
}
```

### Medico.cs
```csharp
namespace HospitalApi.Models.Entities;

public class Medico
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public int EspecialidadId { get; set; }
    public Especialidad? Especialidad { get; set; }
    public List<Cita> Citas { get; set; } = new();
}
```

### Paciente.cs
```csharp
namespace HospitalApi.Models.Entities;

public class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public List<Cita> Citas { get; set; } = new();
}
```

### Cita.cs
```csharp
namespace HospitalApi.Models.Entities;

public class Cita
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = "";
    public string Estado { get; set; } = "Programada";
    public int MedicoId { get; set; }
    public Medico? Medico { get; set; }
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }
}
```

---

## 8. DTOs

### EspecialidadDTO.cs
```csharp
namespace HospitalApi.Models.DTOs;

public class EspecialidadCreateDTO
{
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
}

public class EspecialidadResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int TotalMedicos { get; set; }
}
```

### MedicoDTO.cs
```csharp
namespace HospitalApi.Models.DTOs;

public class MedicoCreateDTO
{
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public int EspecialidadId { get; set; }
}

public class MedicoResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string EspecialidadNombre { get; set; } = "";
}
```

### PacienteDTO.cs
```csharp
namespace HospitalApi.Models.DTOs;

public class PacienteCreateDTO
{
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
}

public class PacienteResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public DateTime FechaNacimiento { get; set; }
    public int TotalCitas { get; set; }
}
```

### CitaDTO.cs
```csharp
namespace HospitalApi.Models.DTOs;

public class CitaCreateDTO
{
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = "";
    public int MedicoId { get; set; }
    public int PacienteId { get; set; }
}

public class CitaResponseDTO
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = "";
    public string Estado { get; set; } = "";
    public string MedicoNombre { get; set; } = "";
    public string PacienteNombre { get; set; } = "";
}
```

---

## 9. AppDbContext

```csharp
using Microsoft.EntityFrameworkCore;
using HospitalApi.Models.Entities;

namespace HospitalApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Especialidad> Especialidades { get; set; }
    public DbSet<Medico> Medicos { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Cita> Citas { get; set; }
}
```

---

## 10. Endpoints

| Verbo | Endpoint | Descripción |
|---|---|---|
| GET | `/api/especialidades` | Todas las especialidades |
| GET | `/api/especialidades/{id}` | Especialidad por Id |
| POST | `/api/especialidades` | Crear especialidad |
| PUT | `/api/especialidades/{id}` | Actualizar especialidad |
| DELETE | `/api/especialidades/{id}` | Eliminar especialidad |
| GET | `/api/medicos` | Todos los médicos |
| GET | `/api/medicos/{id}` | Médico por Id |
| GET | `/api/medicos/especialidad/{especialidadId}` | Médicos por especialidad |
| POST | `/api/medicos` | Crear médico |
| PUT | `/api/medicos/{id}` | Actualizar médico |
| DELETE | `/api/medicos/{id}` | Eliminar médico |
| GET | `/api/pacientes` | Todos los pacientes |
| GET | `/api/pacientes/{id}` | Paciente por Id |
| POST | `/api/pacientes` | Crear paciente |
| GET | `/api/citas` | Todas las citas |
| GET | `/api/citas/{id}` | Cita por Id |
| GET | `/api/citas/medico/{medicoId}` | Citas por médico |
| GET | `/api/citas/paciente/{pacienteId}` | Citas por paciente |
| POST | `/api/citas` | Crear cita |
| PUT | `/api/citas/{id}/estado` | Cambiar estado |

---

## 11. Reglas de negocio

- No se puede eliminar una especialidad que tiene médicos
- No se puede eliminar un médico que tiene citas programadas
- No se puede crear una cita con fecha en el pasado
- No se puede crear una cita si el médico ya tiene una cita programada en esa misma fecha
- Solo se puede cambiar a estados válidos: `Programada`, `Completada`, `Cancelada`

---

## 12. JSONs para probar

### Especialidades
```json
{ "nombre": "Cardiología", "descripcion": "Enfermedades del corazón" }
{ "nombre": "Pediatría", "descripcion": "Atención a niños" }
```

### Médicos
```json
{ "nombre": "Dr. García", "email": "garcia@hospital.com", "telefono": "0991234567", "especialidadId": 1 }
{ "nombre": "Dra. López", "email": "lopez@hospital.com", "telefono": "0997654321", "especialidadId": 2 }
```

### Pacientes
```json
{ "nombre": "Victor", "email": "victor@mail.com", "telefono": "0999999999", "fechaNacimiento": "1999-01-15" }
{ "nombre": "Ana", "email": "ana@mail.com", "telefono": "0988888888", "fechaNacimiento": "1995-05-20" }
```

### Citas válida
```json
{ "fecha": "2026-07-01T10:00:00", "motivo": "Chequeo general", "medicoId": 1, "pacienteId": 1 }
```

### Cita inválida — mismo médico mismo horario
```json
{ "fecha": "2026-07-01T10:00:00", "motivo": "Segunda cita", "medicoId": 1, "pacienteId": 2 }
```

### Cambiar estado
```json
"Completada"
```

---

## 13. Orden de pruebas

1. POST especialidades
2. POST médicos
3. POST pacientes
4. POST citas válidas
5. POST cita con fecha en el pasado → debe fallar
6. POST cita con médico ocupado → debe fallar
7. GET citas por médico
8. GET citas por paciente
9. PUT cambiar estado
10. DELETE médico con citas → debe fallar
11. DELETE especialidad con médicos → debe fallar