using Microsoft.Extensions.DependencyInjection;
using VideoHighlighter.Application.Common.Interfaces;
using VideoHighlighter.Infrastructure.Services;

namespace VideoHighlighter.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<IYouTubeService, YoutubeExplodeService>();
            
            return services;
        }
    }
}
