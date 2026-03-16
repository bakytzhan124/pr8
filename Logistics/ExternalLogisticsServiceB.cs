using System;

namespace pr8.Logistics
{
    public class ExternalLogisticsServiceB
    {
        public void SendPackage(string packageInfo)
        {
            Console.WriteLine($"ServiceB sending {packageInfo}");
        }

        public string CheckPackageStatus(string code)
        {
            return $"ServiceB status for {code}";
        }
    }
}