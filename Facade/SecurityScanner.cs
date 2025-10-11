using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Facade
{
    public class SecurityScanner
    {
        public IEnumerable<string> SecurityScan(string githubUrl)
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