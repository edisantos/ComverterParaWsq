using Laboratorio.worker.Services.Data;
using Laboratorio.worker.Services.Domain.Entities;
using Laboratorio.worker.Services.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio.worker.Services.Domain.Repositories
{
    public class AuditoriaLogsRepository : IAuditoriaLogsRepository
    {
        private readonly DataContexto _dataContexto;

        public AuditoriaLogsRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }
        public async Task Cadastrar(AuditoriaLogs auditoriaLogs)
        {
            await _dataContexto.AuditoriaLogs.AddAsync(auditoriaLogs);
            await _dataContexto.SaveChangesAsync();
        }
    }
}
