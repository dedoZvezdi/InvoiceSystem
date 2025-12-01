using System.IO;
using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Template
{
    public class XmlExporter : InvoiceExporter
    {
        protected override void WriteHeader(StreamWriter writer)
        {
            writer.WriteLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            writer.WriteLine("<Invoice>");
        }

        protected override void WriteContent(StreamWriter writer, Invoice invoice)
        {
            writer.WriteLine($"  <ExpenseName>{invoice.ExpenseName}</ExpenseName>");
            writer.WriteLine($"  <Amount>{invoice.Amount}</Amount>");
            writer.WriteLine($"  <Date>{invoice.Date:yyyy-MM-dd}</Date>");
            writer.WriteLine("  <Employee>");
            writer.WriteLine($"    <Name>{invoice.Employee.Name}</Name>");
            writer.WriteLine($"    <Position>{invoice.Employee.Position}</Position>");
            writer.WriteLine("  </Employee>");
        }

        protected override void WriteFooter(StreamWriter writer)
        {
            writer.WriteLine("</Invoice>");
        }
    }
}
