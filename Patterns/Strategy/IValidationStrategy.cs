using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Strategy
{
    public interface IValidationStrategy
    {
        bool Validate(Invoice invoice);
    }
}
