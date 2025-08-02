namespace System.Domain.Application.Customers.Dto
{
    public class CustomerDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string CPF { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool CanUseCredit { get; set; }
    }
}
