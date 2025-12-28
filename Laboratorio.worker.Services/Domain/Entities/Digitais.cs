using System.ComponentModel.DataAnnotations.Schema;

namespace Laboratorio.worker.Services.Domain.Entities
{
    [Table("TbDigitais")]
    public class Digitais
    {
        public int Id { get; set; }
        public int IdDedo { get; set; }
        public string? DescricaoDedo { get; set; }
        public byte[]? DigitaisBlobs { get; set; }
        public DateTime DataCadastro { get; set; }
        public ICollection<Auditoria>? Auditoria { get; set; }
        
    }
}
