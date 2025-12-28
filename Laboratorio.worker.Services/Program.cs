using Laboratorio.worker.Services;
using Laboratorio.worker.Services.Domain.Interfaces;
using Laboratorio.worker.Services.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddDbContext<Laboratorio.worker.Services.Data.DataContexto>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);
});
builder.Services.AddScoped<IAuditoriaRepository, AuditoriaRepository>();
builder.Services.AddScoped<IDigitaisWsqRepository, DigitaisWsqRepository>();
builder.Services.AddScoped<IAuditoriaLogsRepository, AuditoriaLogsRepository>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
