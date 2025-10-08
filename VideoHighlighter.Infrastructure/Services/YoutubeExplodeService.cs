using System.Diagnostics;
using VideoHighlighter.Application.Common.Interfaces;
using YoutubeExplode;

namespace VideoHighlighter.Infrastructure.Services
{
    public class YoutubeExplodeService : IYouTubeService
    {
        public async Task<string> DownloadVideoAsync(string url, string outputPath)
        {
            var youtube = new YoutubeClient();
            var video = await youtube.Videos.GetAsync(url);

            var ytDlpPath = Path.Combine(AppContext.BaseDirectory, "Tools", "yt-dlp.exe");

            if (!File.Exists(ytDlpPath))
                throw new FileNotFoundException($"yt-dlp não encontrado em: {ytDlpPath}");
            
            var arguments = $"-f best -o \"{outputPath}\\%(title)s.%(ext)s\" {url}";

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = ytDlpPath,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
                throw new Exception($"Erro ao baixar vídeo: {error}");

            return output;            
        }
    }
}
