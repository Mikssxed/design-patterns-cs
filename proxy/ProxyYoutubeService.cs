using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.proxy
{
    public class ProxyYoutubeService : IYoutubeService
    {
        private readonly YoutubeService _youtubeService;
        private Dictionary<int, byte[]> _cache = new Dictionary<int, byte[]>();

        public ProxyYoutubeService()
        {
            _youtubeService = new YoutubeService();
        }

        public byte[] GetVideo(int videoId)
        {
            if (_cache.TryGetValue(videoId, out var cachedVideo))
            {
                Console.WriteLine("Fetching video from cache...");
                return cachedVideo;
            }

            var video = _youtubeService.GetVideo(videoId);
            _cache.Add(videoId, video);

            return video;
        }
    }
}