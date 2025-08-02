using MediatR;

namespace System.Domain.Application.Users.CreateUsers
{
    public class CreateUsersCommand : IRequest<CreateUsersResult>
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public DateTime BirthDate { get; set; }
        public string Name { get; set; }
    }
}
