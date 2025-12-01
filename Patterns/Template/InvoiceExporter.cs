using System.IO;
using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Template
{
    public abstract class InvoiceExporter
    {
        public void Export(Invoice invoice, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                WriteHeader(writer);
                WriteContent(writer, invoice);
                WriteFooter(writer);
            }
        }

        protected abstract void WriteHeader(StreamWriter writer);
        protected abstract void WriteContent(StreamWriter writer, Invoice invoice);
        protected abstract void WriteFooter(StreamWriter writer);
    }
}
