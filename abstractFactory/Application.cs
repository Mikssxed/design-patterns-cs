using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.abstractFactory
{
    public class Application
    {
        private IUIElementFactory _elementFactory;

        public Application(IUIElementFactory factory)
        {
            _elementFactory = factory;
        }

        public void RenderUI()
        {
            var button = _elementFactory.CreateButton();
            var textbox = _elementFactory.CreateTextbox();

            button.Render();
            textbox.Render();
        }
    }
}