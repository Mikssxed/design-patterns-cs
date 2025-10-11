using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Facade
{
    public class QualityScanner
    {
        public IEnumerable<string> QualityScan(string githubUrl)
        {
            Console.WriteLine($"Scanning repository at {githubUrl}...");

            return new List<string>()
            {
                "Error1",
                "Error2",
            };
        }
    }
}