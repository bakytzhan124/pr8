using System;
using pr8.Reports;
using pr8.Logistics;

namespace pr8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== REPORT SYSTEM (DECORATOR) ===");

            IReport report = new SalesReport();
            report = new DateFilterDecorator(report, "2024-01-01", "2024-12-31");
            report = new SortingDecorator(report, "Amount");
            report = new CsvExportDecorator(report);

            Console.WriteLine(report.Generate());

            Console.WriteLine("\n=== DELIVERY SYSTEM (ADAPTER) ===");

            IInternalDeliveryService service =
                DeliveryServiceFactory.Create("A");

            service.DeliverOrder("1001");
            Console.WriteLine(service.GetDeliveryStatus("1001"));
        }
    }
}