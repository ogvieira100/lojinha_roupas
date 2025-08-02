using Util.Domain;

namespace System.Domain.Models
{
    public class ProfilexUsers: BaseEntity
    {
        public long ProfileId { get; set; }
        public virtual Profile Profile { get; set; }
        public long UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
