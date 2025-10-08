namespace VideoHighlighter.Application.Common.Interfaces
{
    public interface IYouTubeService
    {
        Task<string> DownloadVideoAsync(string url, string outputPath);
    }
}
