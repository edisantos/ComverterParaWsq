
namespace Laboratorio.worker.Services.Domain.Entities
{
    public class DigitaisWsq
    {
        public int Id { get; set; }
        public int idDedo { get; set; }
        public string? DescricaoDedo { get; set; }
        public byte[]? DigitaisBlobsWsq { get; set; }
        public int IdDigitais { get; set; }
        public DateTime DataRegistro { get; set; }
       
    }
}
