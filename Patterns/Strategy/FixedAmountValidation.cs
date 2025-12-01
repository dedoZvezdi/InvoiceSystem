using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Strategy
{
    public class FixedAmountValidation : IValidationStrategy
    {
        private readonly decimal _limit;

        public FixedAmountValidation(decimal limit)
        {
            _limit = limit;
        }

        public bool Validate(Invoice invoice)
        {
            return invoice.Amount <= _limit;
        }
    }
}
