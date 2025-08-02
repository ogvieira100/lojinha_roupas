using System;
using System.Domain.Models;

namespace System.Domain.Models.Sales
{
    public class Sale : BaseEntity
    {
        public long CustomerId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; } = true;
        public string PaymentType { get; set; } = string.Empty;
        public virtual Customers.Customer Customer { get; set; }
    }
}
