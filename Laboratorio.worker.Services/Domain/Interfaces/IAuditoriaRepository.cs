using Laboratorio.worker.Services.Domain.Entities;

namespace Laboratorio.worker.Services.Domain.Interfaces
{
    public interface IAuditoriaRepository
    {
        Task<IEnumerable<Auditoria>> GetAuditoriasAsync(int estado);
        Task AtualizarEstado(int auditoriaId, int novoEstado);
    }
}
