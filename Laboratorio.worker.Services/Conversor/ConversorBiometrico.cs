using System.Diagnostics;

namespace Laboratorio.worker.Services.Conversor
{
    public class ConversorBiometrico
    {
        public static byte[] ConverterParaWsq(byte[] imagemBytes, string pastaTempRoot)
        {
            // 1. Criar caminhos temporários
            if (!Directory.Exists(pastaTempRoot)) Directory.CreateDirectory(pastaTempRoot);
            string id = Guid.NewGuid().ToString();
            string pathEntrada = Path.Combine(pastaTempRoot, id + ".jpg");
            string pathRaw = Path.Combine(pastaTempRoot, id + ".raw");
            string pathWsq = Path.Combine(pastaTempRoot, id + ".wsq");
            string pathCwsq = @"F:\Laboratorio\Converso Wsq\worker\Laboratorio.worker\Laboratorio.worker.Services\Conversor\cwsq.exe";

            try
            {
                // 2. Salvar o byte[] do banco em um arquivo físico para o ImageMagick ler
                File.WriteAllBytes(pathEntrada, imagemBytes);

                int largura, altura;

                // PASSO 1: Criar o RAW
                using (var image = new ImageMagick.MagickImage(pathEntrada))
                {
                    image.ColorSpace = ImageMagick.ColorSpace.Gray;
                    largura = (int)image.Width;
                    altura = (int)image.Height;
                    image.Write(pathRaw, ImageMagick.MagickFormat.Gray);
                }

                // PASSO 2: CWSQ
                string argumentos = $".75 wsq \"{pathRaw}\" -raw_in {largura},{altura},8,500";

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = pathCwsq,
                    Arguments = argumentos,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true
                };

                using (Process process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                    if (process.ExitCode != 0)
                    {
                        string erro = process.StandardError.ReadToEnd();
                        throw new Exception($"Erro CWSQ: {erro}");
                    }
                }

                // 3. Ler o arquivo WSQ gerado para retornar como byte[]
                return File.ReadAllBytes(pathWsq);
            }
            finally
            {
                // Limpeza rigorosa dos arquivos temporários
                if (File.Exists(pathEntrada)) File.Delete(pathEntrada);
                if (File.Exists(pathRaw)) File.Delete(pathRaw);
                if (File.Exists(pathWsq)) File.Delete(pathWsq);
            }
        }

        public static byte[] ConverterParaWsq2(byte[] pngBytes)
        {

            
            // 1. Define o caminho em C:\ProgramData\ImageTempWsq
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string pastaTemp = Path.Combine(programData, "ImageTempWsq");

            // Garante que a pasta existe
            if (!Directory.Exists(pastaTemp))
            {
                Directory.CreateDirectory(pastaTemp);
            }

            // 2. Define nomes únicos para não haver conflito se o Worker processar vários ao mesmo tempo
            string id = Guid.NewGuid().ToString();
            string pathEntradaPng = Path.Combine(pastaTemp, $"{id}.png");
            string pathRaw = Path.Combine(pastaTemp, $"{id}.raw");
            string pathCwsq = @"F:\Laboratorio\Converso Wsq\worker\Laboratorio.worker\Laboratorio.worker.Services\Conversor\cwsq.exe";

            try
            {
                // 3. PNG -> RAW (Usando Magick.NET)
                int largura, altura;
                using (var image = new ImageMagick.MagickImage(pngBytes))
                {
                    image.ColorSpace = ImageMagick.ColorSpace.Gray;
                    largura = (int)image.Width;
                    altura = (int)image.Height;
                    image.Write(pathRaw, ImageMagick.MagickFormat.Gray);
                }

                // 4. Executa o CWSQ (Motor NIST)
                // O cwsq.exe criará um arquivo .wsq com o mesmo nome do .raw
                string argumentos = $".75 wsq \"{pathRaw}\" -raw_in {largura},{altura},8,500";

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = pathCwsq,
                    Arguments = argumentos,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true
                };

                using (Process process = Process.Start(startInfo))
                {
                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        string erro = process.StandardError.ReadToEnd();
                        throw new Exception($"O motor CWSQ retornou erro: {erro}");

                    }
                }

                // 5. O arquivo de saída terá o mesmo nome do RAW, mas com extensão .wsq
                string arquivoWsqGerado = Path.ChangeExtension(pathRaw, ".wsq");

                if (File.Exists(arquivoWsqGerado))
                {
                    byte[] wsqBytes = File.ReadAllBytes(arquivoWsqGerado);

                    // Limpeza imediata do arquivo gerado
                    File.Delete(arquivoWsqGerado);

                    return wsqBytes;
                }

                throw new Exception("Erro: O motor CWSQ não gerou o arquivo de saída.");
            }
            finally
            {
                // Limpeza dos rastros
                if (File.Exists(pathEntradaPng)) File.Delete(pathEntradaPng);
                if (File.Exists(pathRaw)) File.Delete(pathRaw);
            }
        }
    }
}
