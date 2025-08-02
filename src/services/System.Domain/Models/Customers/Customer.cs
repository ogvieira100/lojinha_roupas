using System.Domain.Models;
using Util.Domain;

namespace System.Domain.Models.Customers
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool CanUseCredit { get; set; } = false;
    }
}
