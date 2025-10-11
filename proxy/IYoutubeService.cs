using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.proxy
{
    public interface IYoutubeService
    {
        byte[] GetVideo(int videoId);
    }
}