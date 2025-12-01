using System;
using InvoiceSystem.Patterns.Template;

namespace InvoiceSystem.Patterns.Factory
{
    public static class ExporterFactory
    {
        public static InvoiceExporter CreateExporter(string format)
        {
            switch (format.ToLower())
            {
                case "xml":
                    return new XmlExporter();
                case "json":
                    return new JsonExporter();
                case "csv":
                    return new CsvExporter();
                default:
                    throw new ArgumentException("Invalid format. Available formats: xml, json, csv");
            }
        }
    }
}
