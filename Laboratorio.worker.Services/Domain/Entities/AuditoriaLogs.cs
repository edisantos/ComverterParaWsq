namespace Laboratorio.worker.Services.Domain.Entities
{
    public class AuditoriaLogs
    {
        public int Id { get; set; }
        public int IdDigitais { get; set; }
        public string? Mensagem { get; set; }
        public DateTime DataRegistro { get; set; }
    }
}
