using Microsoft.AspNetCore.Identity;

namespace System.Domain.Models
{
    public class ApplicationUser : IdentityUser<long>
    {

        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        /**/
        public DateTime? DateUpdated { get; set; }
        public long? IdUserUpdated { get; set; }
        public DateTime? DateDeleted { get; set; }
        public long? IdUserDeleted { get; set; }
        public DateTime DateCreated { get; set; }
        public long IdUserInserted { get; set; }
        public bool Active { get; set; }
        /**/

        public virtual IEnumerable<ProfilexUsers> ProfilexUsers { get; set; } = new List<ProfilexUsers>();

        public ApplicationUser()
        {
            DateCreated = DateTime.Now;
            Active = true;
        }
    }
}
