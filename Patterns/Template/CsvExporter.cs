using System.IO;
using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Template
{
    public class CsvExporter : InvoiceExporter
    {
        protected override void WriteHeader(StreamWriter writer)
        {
            writer.WriteLine("ExpenseName,Amount,Date,EmployeeName,EmployeePosition");
        }

        protected override void WriteContent(StreamWriter writer, Invoice invoice)
        {
            writer.WriteLine($"{invoice.ExpenseName},{invoice.Amount},{invoice.Date:yyyy-MM-dd},{invoice.Employee.Name},{invoice.Employee.Position}");
        }

        protected override void WriteFooter(StreamWriter writer)
        {
        }
    }
}
