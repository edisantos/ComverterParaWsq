using Laboratorio.worker.Services.Data;
using Laboratorio.worker.Services.Domain.Entities;
using Laboratorio.worker.Services.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio.worker.Services.Domain.Repositories
{
    public class AuditoriaRepository : IAuditoriaRepository
    {
        private readonly DataContexto _dataContexto;

        public AuditoriaRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task AtualizarEstado(int auditoriaId, int novoEstado)
        {
            var resultado = await _dataContexto.Set<Auditoria>()
                            .FirstOrDefaultAsync(a => a.Id == auditoriaId);
            if(resultado == null)
                return;

             resultado.Estado = novoEstado;
            //_dataContexto.Entry(resultado).CurrentValues.SetValues(auditoria);
            //   _dataContexto.Set<Auditoria>().Update(resultado);
            await _dataContexto.SaveChangesAsync();
            
        }

        public async Task<IEnumerable<Auditoria>> GetAuditoriasAsync(int estado)
        {
            var resultado = await _dataContexto.Set<Auditoria>()
                            .Include(a => a.Digitais)
                            .Where(a => a.Estado == estado)
                            .ToListAsync();

            return resultado;

        }
    }
}
