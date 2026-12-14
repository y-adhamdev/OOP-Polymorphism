abstract class ReportExporter
{
    public abstract void Export(string data);
}

class PdfReportExporter : ReportExporter
{
    public override void Export(string data)
    {
        System.Console.WriteLine($"Hisobot {data} formatda eksport qilindi.");
    }
}

class CsvReportExporter : ReportExporter
{
     public override void Export(string data)
    {
        System.Console.WriteLine($"Hisobot {data} formatda eksport qilindi.");
    }
}


class Program
{
    static void Main()
    {
        var pdfExporter = new PdfReportExporter();
        var CSVexporter = new CsvReportExporter();
        pdfExporter.Export("PDF");
        CSVexporter.Export("CSV");

        ReportExporter[] reportExporters =
        [
           pdfExporter, CSVexporter
        ];

        foreach(ReportExporter reportExporter in reportExporters)
        {
            reportExporter.Export("....");
        }

    }
}