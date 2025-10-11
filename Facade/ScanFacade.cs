using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.Facade
{
    public class ScanFacade
    {

        private QualityScanner _qualityScanner = new QualityScanner();
        private SecurityScanner _securityScanner = new SecurityScanner();
        private DependencyScanner _dependencyScanner = new DependencyScanner();
        private ReportGenerator _reportGenerator = new ReportGenerator();

        public void Scan(string githubUrl)
        {
            var qualityScanErrors = _qualityScanner.QualityScan(githubUrl);
            var securityScanErrors = _securityScanner.SecurityScan(githubUrl);
            var dependencyScanErrors = _dependencyScanner.DependencyScan(githubUrl);

            _reportGenerator.GenerateReport(qualityScanErrors, securityScanErrors, dependencyScanErrors);
        }
    }
}