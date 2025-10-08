using MediatR;
using Microsoft.AspNetCore.Mvc;
using VideoHighlighter.Application.Videos.Commands.DownloadVideo;

namespace VideoHighlighter.API.Controllers
{
    public class VideoController : Controller
    {
        private readonly IMediator _mediator;

        public VideoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessVideo([FromBody] string youtubeUrl)
        {
            var videoPath = await _mediator.Send(new DownloadVideoCommand(youtubeUrl));            

            return Ok(new { message = "Vídeo processado com sucesso!", output = videoPath });
        }
    }
}
