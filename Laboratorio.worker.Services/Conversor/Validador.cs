namespace Laboratorio.worker.Services.Conversor
{
    public class Validador
    {
        public static bool ValidarIntegridadeWsq(byte[] imagemWsq)
        {
            try
            {
                // Lemos apenas os 2 primeiros bytes do arquivo
                if (imagemWsq == null || imagemWsq.Length < 2) return false;

                // O padrão NIST/FBI exige que o WSQ comece com 0xFF 0xA0
                // FF A0 significa "Start of Image" no algoritmo de Wavelet
                bool temAssinaturaCorreta = imagemWsq[0] == 0xFF && imagemWsq[1] == 0xA0;

                return temAssinaturaCorreta;
            }
            catch
            {
                return false;
            }
        }
    }
}
