using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.abstractFactory
{
    public interface IUIElementFactory
    {
        IButton CreateButton();
        ITextbox CreateTextbox();
    }
}