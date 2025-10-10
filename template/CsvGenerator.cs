using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.template
{
    public class CsvGenerator : Generator
    {
        protected override void GenerateFile()
        {
            Console.WriteLine("CSV generate file");
        }

        protected override void PrepareData()
        {
            Console.WriteLine("CSV prepare data");
        }
    }
}