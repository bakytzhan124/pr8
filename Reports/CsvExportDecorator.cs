namespace pr8.Reports
{
    public class CsvExportDecorator : ReportDecorator
    {
        public CsvExportDecorator(IReport report) : base(report) { }

        public override string Generate()
        {
            return report.Generate() + "Exported to CSV\n";
        }
    }
}