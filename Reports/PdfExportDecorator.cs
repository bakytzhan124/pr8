namespace pr8.Reports
{
    public class PdfExportDecorator : ReportDecorator
    {
        public PdfExportDecorator(IReport report) : base(report) { }

        public override string Generate()
        {
            return report.Generate() + "Exported to PDF\n";
        }
    }
}