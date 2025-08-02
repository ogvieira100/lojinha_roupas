using MediatR;
using System;

namespace System.Domain.Application.Sales.UpdateSales
{
    public class UpdateSalesCommand : IRequest<UpdateSalesResult>
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; } = true;
        public string PaymentType { get; set; }
    }
}
