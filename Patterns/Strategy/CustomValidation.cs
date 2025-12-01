using System;
using InvoiceSystem.Model;

namespace InvoiceSystem.Patterns.Strategy
{
    public class CustomValidation : IValidationStrategy
    {
        private readonly Func<Invoice, bool> _validationLogic;

        public CustomValidation(Func<Invoice, bool> validationLogic)
        {
            _validationLogic = validationLogic;
        }

        public bool Validate(Invoice invoice)
        {
            return _validationLogic(invoice);
        }
    }
}
