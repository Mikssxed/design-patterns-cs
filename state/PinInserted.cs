using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.state
{
    public class PinInserted : State
    {
        public PinInserted(Context context) : base(context)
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
            Console.WriteLine("PIN already inserted.");
        }

        public override void WithdrawCash(int amount)
        {
            if (amount > _context.AvailableCash)
            {
                Console.WriteLine("Insufficient funds in ATM.");
                _context.ChangeState(new NoCard(_context));
            }
            else
            {
                Console.WriteLine($"{amount} withdrawn.");
                _context.AvailableCash -= amount;
                if (_context.AvailableCash == 0)
                {
                    _context.ChangeState(new NoCash(_context));
                }
                else
                {
                    Console.WriteLine("Card ejected.");
                    _context.ChangeState(new NoCard(_context));
                }
            }
        }
    }
}