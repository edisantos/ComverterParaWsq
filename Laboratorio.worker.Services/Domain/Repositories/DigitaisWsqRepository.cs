using Laboratorio.worker.Services.Data;
using Laboratorio.worker.Services.Domain.Entities;
using Laboratorio.worker.Services.Domain.Interfaces;

namespace Laboratorio.worker.Services.Domain.Repositories
{
    public class DigitaisWsqRepository : IDigitaisWsqRepository
    {
        private readonly DataContexto _dataContexto;

        public DigitaisWsqRepository(DataContexto dataContexto)
        {
            _dataContexto = dataContexto;
        }
        public async Task<bool> Cadastrar(DigitaisWsq digitais)
        {
            try
            {
                await _dataContexto.Set<DigitaisWsq>().AddAsync(digitais);
                await _dataContexto.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                throw new Exception(ex.Message);
            }
        }
    }
}
