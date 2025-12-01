using System;

namespace InvoiceSystem.Model
{
    public class Invoice
    {
        public string ExpenseName { get; set; }
        public decimal Amount { get; set; }
        public Employee Employee { get; set; }
        public DateTime Date { get; set; }

        public Invoice(string expenseName, decimal amount, Employee employee)
        {
            ExpenseName = expenseName;
            Amount = amount;
            Employee = employee;
            Date = DateTime.Now;
        }
    }
}
