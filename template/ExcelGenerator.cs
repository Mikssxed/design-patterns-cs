using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.template
{
    public class ExcelGenerator : Generator
    {
        protected override void GenerateFile()
        {
            Console.WriteLine("Excel generate file");
        }

        protected override void PrepareData()
        {
            Console.WriteLine("Excel prepare data");
        }
    }
}