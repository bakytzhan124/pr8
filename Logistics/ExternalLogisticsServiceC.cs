using System;

namespace pr8.Logistics
{
    public class ExternalLogisticsServiceC
    {
        public void Dispatch(string id)
        {
            Console.WriteLine($"ServiceC dispatch {id}");
        }

        public string Status(string id)
        {
            return $"ServiceC status for {id}";
        }
    }
}