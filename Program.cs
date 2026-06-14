using Microsoft.EntityFrameworkCore;
using HospitalApi.Data;
// using HospitalApi.Repositories;
// using HospitalApi.Repositories.Interfaces;
// using HospitalApi.Services;
// using HospitalApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=hospital.db"));

// Repositorios
// builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
// builder.Services.AddScoped<IMedicoRepository, MedicoRepository>();
// builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
// builder.Services.AddScoped<ICitaRepository, CitaRepository>();

// Services
// builder.Services.AddScoped<IEspecialidadService, EspecialidadService>();
// builder.Services.AddScoped<IMedicoService, MedicoService>();
// builder.Services.AddScoped<IPacienteService, PacienteService>();
// builder.Services.AddScoped<ICitaService, CitaService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();