using MediatR;
using System;
using System.Collections.Generic;
using System.Domain.Application.UsersxProfile.CreateUsersxProfile;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.Domain.Application.UsersxProfile.UpdateUsersxProfile
{
    public  class UpdateProfilexUserCommand: CreatexProfilexUserCommand, IRequest<UpdateProfilexUserResult>
    {
        public UpdateProfilexUserCommand()
        {
                
        }
    }
}
