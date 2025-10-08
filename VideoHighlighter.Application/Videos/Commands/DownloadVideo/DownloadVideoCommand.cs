using MediatR;

namespace VideoHighlighter.Application.Videos.Commands.DownloadVideo
{
    public record DownloadVideoCommand(string YoutubeUrl) : IRequest<string>;
}
