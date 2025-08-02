using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace System.Domain.Application.UsersxProfile.CreateUsersxProfile
{
    public class CreatexProfilexUserCommand:IRequest<CreateProfilexUserResult>    
    {
        public long UserId { get; set; }

        public IEnumerable<long> ProfilesId { get; set; }

        public CreatexProfilexUserCommand()
        {
            ProfilesId = new List<long>();  
        }

    }
}
