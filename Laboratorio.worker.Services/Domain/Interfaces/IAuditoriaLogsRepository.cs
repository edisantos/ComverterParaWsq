using Laboratorio.worker.Services.Domain.Entities;

namespace Laboratorio.worker.Services.Domain.Interfaces
{
    public interface IAuditoriaLogsRepository
    {
        Task Cadastrar(AuditoriaLogs auditoriaLogs);
    }
}
