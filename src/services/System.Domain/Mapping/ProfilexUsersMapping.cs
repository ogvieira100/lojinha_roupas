using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models;
using Util.Data;

namespace System.Domain.Mapping
{
    public class ProfilexUsersMapping : BaseMapping<ProfilexUsers>
    {

        public override void Configure(EntityTypeBuilder<ProfilexUsers> builder)
        {

            builder.Property(x => x.UserId)
                   .IsRequired()
                   .HasColumnName("UserId");  
            
            builder.Property(x => x.ProfileId)
                   .IsRequired()
                   .HasColumnName("ProfileId");    

            builder.HasOne(x => x.User)  
                    .WithMany(x => x.ProfilexUsers)
                    .HasForeignKey(x => x.UserId);

            builder.HasOne(x => x.Profile)
                   .WithMany(x => x.ProfilexUsers)
                   .HasForeignKey(x => x.ProfileId);

            builder.ToTable("ProfilexUsers");   
            base.Configure(builder);
        }

        public override TypeDatabase GetTypeDatabase()
        => TypeDatabase.Postgres; // Defina o tipo de banco de dados aqui, se necessário
    }
}
