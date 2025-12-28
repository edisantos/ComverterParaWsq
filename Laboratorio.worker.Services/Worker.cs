using Laboratorio.worker.Services.Conversor;
using Laboratorio.worker.Services.Domain.Entities;
using Laboratorio.worker.Services.Domain.Interfaces;

namespace Laboratorio.worker.Services
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceScopeFactory _scope;
        private int IdDigitais;
        private int IdAudutoria;
        public Worker(ILogger<Worker> logger,
            IServiceScopeFactory scope)
        {
            _logger = logger;
            _scope = scope;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
           
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scope.CreateScope();
                    var auditoriaRepository = scope.ServiceProvider.GetRequiredService<IAuditoriaRepository>();
                    var digitaisWsqRepository = scope.ServiceProvider.GetRequiredService<IDigitaisWsqRepository>();
                    var logs = scope.ServiceProvider.GetRequiredService<IAuditoriaLogsRepository>();

                    await ProcessarAuditoria(auditoriaRepository, digitaisWsqRepository,logs, stoppingToken);
                    _logger.LogInformation("Processamento concluído em {time}", DateTimeOffset.Now);
                }
                catch (Exception ex)
                {

                    _logger.LogError(ex, "Erro ao processar auditoria");
                  
                }
                //if (_logger.IsEnabled(LogLevel.Information))
                //{
                //    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                //}
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }

        private async Task ProcessarAuditoria(IAuditoriaRepository auditoriaRepository,
            IDigitaisWsqRepository digitaisWsqRepository,
            IAuditoriaLogsRepository logs,
            CancellationToken stoppingToken)
        {
            
            try
            {
                var resultado = await auditoriaRepository.GetAuditoriasAsync(10);
                
                if (!resultado.Any())
                {
                    _logger.LogInformation("Nenhuma auditoria encontrada.");
                    await logs.Cadastrar(new AuditoriaLogs
                    {
                        DataRegistro = DateTime.Now,
                        Mensagem = "Nenhuma auditoria encontrada para processamento.",
                        IdDigitais = IdDigitais
                    });
                    return;
                }

                foreach (var auditoria in resultado)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    _logger.LogInformation("Convertendo digital para WSQ: {Id}", auditoria.IdDigitais);
                   IdAudutoria = auditoria.Id;
                    // Pega o blob do banco (byte[])
                    //var caminho = getPastaTemp();
                    byte[] imagemOriginal = auditoria.Digitais.DigitaisBlobs;
                    byte[] wsqBytes = ConversorBiometrico.ConverterParaWsq2(imagemOriginal);
                    IdDigitais = auditoria.IdDigitais;

                    bool ehValido = Validador.ValidarIntegridadeWsq(wsqBytes);
                    if (ehValido == false)
                    {
                        await auditoriaRepository.AtualizarEstado(auditoria.Id, -15);
                        await logs.Cadastrar(new AuditoriaLogs
                        {
                            Mensagem = "Esta imagem não tem uma assinatura válida",
                            IdDigitais = auditoria.IdDigitais,
                            DataRegistro = DateTime.Now


                        });
                    }
                    bool isSucesso = await digitaisWsqRepository.Cadastrar(new DigitaisWsq
                    {
                        idDedo = auditoria.Digitais.IdDedo,
                        DescricaoDedo = auditoria.Digitais.DescricaoDedo,
                        DigitaisBlobsWsq = wsqBytes,
                        IdDigitais = auditoria.IdDigitais,
                        DataRegistro = DateTime.Now
                    });
                    if (isSucesso)
                    {
                        await auditoriaRepository.AtualizarEstado(auditoria.Id,20 );

                        // aqui você processa WSQ, envia API, etc.
                        _logger.LogInformation("Digital {Id} convertida e salva com sucesso.", auditoria.Digitais.Id);
                        await logs.Cadastrar(new AuditoriaLogs
                        {
                            Mensagem = "Digital convertida e salva com sucesso.",
                            IdDigitais = auditoria.IdDigitais,
                            DataRegistro = DateTime.Now


                        });
                    }
                    else
                    {
                        await auditoriaRepository.AtualizarEstado(auditoria.Id, -10);
                    }
                   
                }
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Erro no loop de processamento do Worker" + ex.Message);
                await auditoriaRepository.AtualizarEstado(IdAudutoria, -10);
                //await auditoriaRepository.AtualizarEstado(auditoria.Id, -10);
                await logs.Cadastrar(new AuditoriaLogs
                {
                    Mensagem = "Erro no loop de processamento do Worker" + ex.Message,
                    IdDigitais = IdDigitais,
                    DataRegistro = DateTime.Now,
                   
                });
            }
        }

        public string getPastaTemp()
        {
            //string caminhoProjeto = AppContext.BaseDirectory;
            string pastaTemp = @"F:\Laboratorio\Converso Wsq\worker\Laboratorio.worker\Laboratorio.worker.Services\temp";
            if (!Directory.Exists(pastaTemp))
            {
                Directory.CreateDirectory(pastaTemp);
            }
            return pastaTemp;
        }
    }
}
