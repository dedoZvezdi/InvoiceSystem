using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Strategy
{
    public class PercentageValidation : IValidationStrategy
    {
        private readonly decimal _percentage;

        public PercentageValidation(decimal percentage)
        {
            _percentage = percentage;
        }

        public bool Validate(Invoice invoice)
        {
            if (invoice.Employee.Salary <= 0) return false;
            decimal limit = invoice.Employee.Salary * (_percentage / 100);
            return invoice.Amount <= limit;
        }
    }
}
