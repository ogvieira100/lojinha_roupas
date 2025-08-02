using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models;
using Util.Data;

namespace System.Domain.Mapping
{
    public class FunctionalityxProfilesMapping : BaseMapping<FunctionalityxProfiles>
    {

        public override void Configure(EntityTypeBuilder<FunctionalityxProfiles> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.FuncionalityId)
                .IsRequired()
                .HasColumnName("FunctionalityId");  

            builder.Property(x => x.ProfileId)
                .IsRequired()
                .HasColumnName("ProfileId");

            builder.HasOne(x=>x.Functionality)
                .WithMany(x=>x.FunctionalityxProfiles)
                .HasForeignKey(x=>x.FuncionalityId);

            builder.HasOne(x => x.Profile)  
                .WithMany(x => x.FunctionalityxProfiles)
                .HasForeignKey(x => x.ProfileId);

            builder.ToTable("FunctionalityxProfiles");
        }

        public override TypeDatabase GetTypeDatabase()
        => TypeDatabase.Postgres; // Defina o tipo de banco de dados aqui, se necessário
    }
}
