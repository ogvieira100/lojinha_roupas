using System;
using System.Domain.Models;

namespace System.Domain.Models.CustomerCredits
{
    public class CustomerCredit : BaseEntity
    {
        public long CustomerId { get; set; }
        public long SaleId { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime CreditDate { get; set; } = DateTime.Now;
        public virtual Customers.Customer Customer { get; set; }
        public virtual Sales.Sale Sale { get; set; }
    }
}
