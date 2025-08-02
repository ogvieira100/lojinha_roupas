using System;

namespace System.Domain.Application.Sales.Dto
{
    public class SaleDto
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public string PaymentType { get; set; }
    }
}
