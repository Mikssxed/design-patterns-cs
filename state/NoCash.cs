using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.state
{
    public class NoCash : State
    {
        public NoCash(Context context) : base(context)
        {
        }
        public override void EjectCard()
        {
            Console.WriteLine("Sorry, no cash available. Card ejected.");
        }

        public override void InsertCard()
        {
            Console.WriteLine("No cash available.");
        }

        public override void InsertPin(int pin)
        {
            Console.WriteLine("No cash available.");
        }

        public override void WithdrawCash(int amount)
        {
            Console.WriteLine("No cash available.");
        }
    }
}