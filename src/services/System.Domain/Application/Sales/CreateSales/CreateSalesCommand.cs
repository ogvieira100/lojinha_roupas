using MediatR;
using System;

namespace System.Domain.Application.Sales.CreateSales
{
    public class CreateSalesCommand : IRequest<CreateSalesResult>
    {
        public long CustomerId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; } = true;
        public string PaymentType { get; set; }
    }
}
