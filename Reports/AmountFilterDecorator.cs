namespace pr8.Reports
{
    public class AmountFilterDecorator : ReportDecorator
    {
        private double minAmount;

        public AmountFilterDecorator(IReport report, double amount)
            : base(report)
        {
            minAmount = amount;
        }

        public override string Generate()
        {
            return report.Generate() +
                   $"Filtered by amount > {minAmount}\n";
        }
    }
}