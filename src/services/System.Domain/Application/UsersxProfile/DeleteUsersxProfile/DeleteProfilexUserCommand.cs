using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.Domain.Application.UsersxProfile.DeleteUsersxProfile
{
    public class DeleteProfilexUserCommand : IRequest<DeleteProfilexUserResult>
    {
        public long Id { get; set; }
        public DeleteProfilexUserCommand()
        {
        }
    }
}
