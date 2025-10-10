using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.template
{
    public class PdfGenerator : Generator
    {
        protected override void GenerateFile()
        {
            Console.WriteLine("PDF generate file");
        }

        protected override void PrepareData()
        {
            Console.WriteLine("PDF prepare data");
        }

        protected override void GetData()
        {
            Console.WriteLine("PDF get data");
        }
    }
}