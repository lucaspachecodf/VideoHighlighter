using MediatR;
using VideoHighlighter.Application.Common.Interfaces;

namespace VideoHighlighter.Application.Videos.Commands.DownloadVideo
{
    public class DownloadVideoCommandHandler : IRequestHandler<DownloadVideoCommand, string>
    {
        private readonly IYouTubeService _youTubeService;

        public DownloadVideoCommandHandler(IYouTubeService youTubeService)
        {
            _youTubeService = youTubeService;
        }

        public async Task<string> Handle(DownloadVideoCommand request, CancellationToken cancellationToken)
        {            
            var outputDir = Path.Combine(AppContext.BaseDirectory, "videos");
            Directory.CreateDirectory(outputDir);

            return await _youTubeService.DownloadVideoAsync(request.YoutubeUrl, outputDir);
        }
    }
}
