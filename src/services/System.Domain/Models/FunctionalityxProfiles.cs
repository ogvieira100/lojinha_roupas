using Util.Domain;

namespace System.Domain.Models
{
    public class FunctionalityxProfiles:BaseEntity
    {
        public long FuncionalityId { get; set; }
        public virtual Functionality Functionality  { get; set; }
        public long ProfileId { get; set; }
        public virtual Profile Profile { get; set; }

    }
}
