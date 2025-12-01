using System;
using InvoiceSystem.Model;
using InvoiceSystem.Patterns.Factory;
using InvoiceSystem.Patterns.Strategy;

namespace InvoiceSystem.Controller
{
    public class InvoiceController
    {
        private Employee _employee;
        private Invoice _invoice;
        private IValidationStrategy _validationStrategy;

        public void SetEmployee(string name, string position, decimal salary)
        {
            _employee = new Employee(name, position, salary);
        }

        public void CreateInvoice(string expense, decimal amount)
        {
            if (_employee == null)
            {
                throw new InvalidOperationException("Employee must be set before creating an invoice.");
            }
            _invoice = new Invoice(expense, amount, _employee);
        }

        public void SetValidationStrategy(IValidationStrategy strategy)
        {
            _validationStrategy = strategy;
        }

        public bool ValidateInvoice()
        {
            if (_invoice == null || _validationStrategy == null)
            {
                throw new InvalidOperationException("Invoice and Validation Strategy must be set.");
            }
            return _validationStrategy.Validate(_invoice);
        }

        public void ExportInvoice(string format, string filePath)
        {
            if (_invoice == null)
            {
                throw new InvalidOperationException("No invoice to export.");
            }

            var exporter = ExporterFactory.CreateExporter(format);
            exporter.Export(_invoice, filePath);
        }
    }
}
