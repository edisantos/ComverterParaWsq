namespace Laboratorio.worker.Services.Domain.Entities
{
    public class Auditoria
    {
        public int Id { get; set; }
        public int Estado { get; set; }
        public int IdDigitais { get; set; }
        public Digitais? Digitais { get; set; }
        public DateTime DataRegistro { get; set; }
       
    }
}
