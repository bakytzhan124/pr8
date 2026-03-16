namespace pr8.Reports
{
    public class SalesReport : IReport
    {
        public string Generate()
        {
            return "Sales Report\nOrder1: $100\nOrder2: $200\n";
        }
    }
}