using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.proxy
{
    public class YoutubeService : IYoutubeService
    {
        public byte[] GetVideo(int videoId)
        {
            Console.WriteLine("Fetching video from YouTube server...");

            return new byte[videoId];
        }
    }
}