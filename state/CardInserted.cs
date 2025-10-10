using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.state
{
    public class CardInserted : State
    {
        public CardInserted(Context context) : base(context)
        {
        }
        public override void EjectCard()
        {
            Console.WriteLine("Card ejected.");
            _context.ChangeState(new NoCard(_context));
        }

        public override void InsertCard()
        {
            Console.WriteLine("Card already inserted.");
        }

        public override void InsertPin(int pin)
        {
            if (pin == 888)
            {
                Console.WriteLine("Correct PIN.");
                _context.ChangeState(new PinInserted(_context));
            }
            else
            {
                Console.WriteLine("Incorrect PIN. Ejecting card.");
                _context.ChangeState(new NoCard(_context));
            }
        }

        public override void WithdrawCash(int amount)
        {
            Console.WriteLine("Enter PIN first.");
        }
    }
}