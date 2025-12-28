using Laboratorio.worker.Services.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio.worker.Services.Data
{
    public class DataContexto : DbContext
    {
        public DataContexto(DbContextOptions<DataContexto> options) : base(options)
        {

        }

        public DbSet<Auditoria> Auditoria { get; set; }
        public DbSet<Digitais> Digitais { get; set; }
        public DbSet<DigitaisWsq> DigitaisWsq { get; set; }
        public DbSet<AuditoriaLogs> AuditoriaLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Auditoria>()
                    .HasOne(a => a.Digitais)
                    .WithMany(d => d.Auditoria)
                    .HasForeignKey(a => a.IdDigitais);

            //modelBuilder.Entity<DigitaisWsq>(entity =>
            //{
            //    entity.HasKey(e => e.Id);

            //    entity.HasOne(e => e.Digitais)
            //          .WithMany() // ou .WithMany(d => d.DigitaisWsq) se existir
            //          .HasForeignKey(e => e.IdDigitais)
            //          .OnDelete(DeleteBehavior.Restrict);
            //});

            base.OnModelCreating(modelBuilder);
        }
    }
}
