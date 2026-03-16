namespace pr8.Reports
{
    public class DateFilterDecorator : ReportDecorator
    {
        private string startDate;
        private string endDate;

        public DateFilterDecorator(IReport report, string start, string end)
            : base(report)
        {
            startDate = start;
            endDate = end;
        }

        public override string Generate()
        {
            return report.Generate() +
                   $"Filtered by date: {startDate} - {endDate}\n";
        }
    }
}