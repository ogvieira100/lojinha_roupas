using MediatR;
using System.Domain.Application.Profile.CreateProfiles;

namespace System.Domain.Application.Profile.UpdateProfiles
{
    public class UpdateProfilesCommand: CreateProfileCommand,IRequest<UpdateProfilesResult>
    {
        public long Id { get; set; }
    }
}
