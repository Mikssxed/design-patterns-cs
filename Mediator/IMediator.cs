using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Mediator
{
    public interface IMediator
    {
        void Notify(Component sender, string eventInfo);
    }
}