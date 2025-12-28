using Laboratorio.worker.Services.Domain.Entities;

namespace Laboratorio.worker.Services.Domain.Interfaces
{
    public interface IDigitaisWsqRepository
    {
        Task <bool>Cadastrar(DigitaisWsq digitais);
    }
}
