using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Session;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MusicTracker
{
    /// <summary>
    /// Logs when audio playback starts and stops.
    /// </summary>
    public class PlaybackTracker : IHostedService
    {
        private readonly ISessionManager _sessionManager;
        private readonly ILogger<PlaybackTracker> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaybackTracker"/> class.
        /// </summary>
        /// <param name="sessionManager">The session manager.</param>
        /// <param name="logger">The logger.</param>
        public PlaybackTracker(ISessionManager sessionManager, ILogger<PlaybackTracker> logger)
        {
            _sessionManager = sessionManager;
            _logger = logger;
        }

        /// <inheritdoc />
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _sessionManager.PlaybackStart += OnPlaybackStart;
            _sessionManager.PlaybackStopped += OnPlaybackStopped;
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _sessionManager.PlaybackStart -= OnPlaybackStart;
            _sessionManager.PlaybackStopped -= OnPlaybackStopped;
            return Task.CompletedTask;
        }

        private void OnPlaybackStart(object? sender, PlaybackProgressEventArgs e)
        {
            if (e.Item?.MediaType == MediaType.Audio)
            {
                _logger.LogInformation("Started: {Name}", e.Item.Name);
            }
        }

        private void OnPlaybackStopped(object? sender, PlaybackStopEventArgs e)
        {
            if (e.Item?.MediaType == MediaType.Audio)
            {
                _logger.LogInformation("Stopped: {Name}", e.Item.Name);
            }
        }
    }
}
