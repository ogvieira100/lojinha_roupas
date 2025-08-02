using MediatR;

namespace System.Domain.Application.Users.DeleteUsers
{
    public class DeleteUsersCommand:IRequest<DeleteUsersResult>
    {
        public long Id { get; set; }

    }
}
