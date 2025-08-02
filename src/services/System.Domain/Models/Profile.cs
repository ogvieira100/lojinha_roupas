using Util.Domain;

namespace System.Domain.Models
{
    public enum ProfileType
    {

        User = 1,
        Admin =2,
        Guest = 3
    }   
    public class Profile: BaseEntity
    {
        public string Name { get; set; } = string.Empty;    

        public string Description { get; set; } = string.Empty; 

        public ProfileType Type { get; set; } = ProfileType.User;

        public virtual List<FunctionalityxProfiles> FunctionalityxProfiles { get; set; }
        public virtual List<ProfilexUsers> ProfilexUsers { get; set; } = new List<ProfilexUsers>();  
        public Profile()
        {
            FunctionalityxProfiles = new List<FunctionalityxProfiles>();    
        }
    }
}
