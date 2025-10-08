using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Mediator
{
    public class RegisterClientView : IMediator
    {

        private Button _registerButton;
        private Checkbox _clientType;

        public RegisterClientView(Button registerButton, Checkbox clientType)
        {
            _registerButton = registerButton;
            _registerButton.SetMediator(this);

            _clientType = clientType;
            _clientType.SetMediator(this);
        }
        public void Notify(Component sender, string eventInfo)
        {

            if (eventInfo == "Check")
            {
                _registerButton.Render();
            }

            if (eventInfo == "Click")
            {
                _clientType.Save();
            }
        }
    }
}