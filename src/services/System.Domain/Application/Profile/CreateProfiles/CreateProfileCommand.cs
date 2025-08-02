using MediatR;
using System.Domain.Models;

namespace System.Domain.Application.Profile.CreateProfiles
{
    public class CreateProfileCommand:IRequest<CreateProfileResult>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IEnumerable<FunctionalityType> FunctionalityTypes { get; set; }
        public ProfileType Type { get; set; }
        public CreateProfileCommand()
        {
            FunctionalityTypes =  new List<FunctionalityType>();
        }
    }
}
