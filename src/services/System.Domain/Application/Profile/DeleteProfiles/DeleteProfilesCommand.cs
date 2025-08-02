using MediatR;

namespace System.Domain.Application.Profile.DeleteProfiles
{
    public class DeleteProfilesCommand:IRequest<DeleteProfilesResult>
    {
        public long Id { get; set; }
    }   
   
}
