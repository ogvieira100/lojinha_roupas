using MediatR;
using System.Domain.Application.Users.CreateUsers;

namespace System.Domain.Application.Users.UpdateUsers
{
    public class UpdateUsersCommand : CreateUsersCommand, IRequest<UpdateUsersResult>
    {
        public long Id  { get; set; }
    }
}
