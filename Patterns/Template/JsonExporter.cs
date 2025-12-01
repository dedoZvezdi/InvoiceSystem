using System.IO;
using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Template
{
    public class JsonExporter : InvoiceExporter
    {
        protected override void WriteHeader(StreamWriter writer)
        {
            writer.WriteLine("{");
        }

        protected override void WriteContent(StreamWriter writer, Invoice invoice)
        {
            writer.WriteLine($"  \"ExpenseName\": \"{invoice.ExpenseName}\",");
            writer.WriteLine($"  \"Amount\": {invoice.Amount},");
            writer.WriteLine($"  \"Date\": \"{invoice.Date:yyyy-MM-dd}\",");
            writer.WriteLine("  \"Employee\": {");
            writer.WriteLine($"    \"Name\": \"{invoice.Employee.Name}\",");
            writer.WriteLine($"    \"Position\": \"{invoice.Employee.Position}\"");
            writer.WriteLine("  }");
        }

        protected override void WriteFooter(StreamWriter writer)
        {
            writer.WriteLine("}");
        }
    }
}
