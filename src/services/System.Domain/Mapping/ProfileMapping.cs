using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models;
using Util.Data;

namespace System.Domain.Mapping
{
    public class ProfileMapping : BaseMapping<Profile>
    {
        public override void Configure(EntityTypeBuilder<Profile> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("Name");

            builder.Property(x => x.Description)
                .IsRequired()
                .HasColumnName("Description");

            builder.Property(x => x.Type)
                .IsRequired()
                .HasColumnName("Type")
                .HasMaxLength(200)   
                .HasConversion<string>(); 

            builder.ToTable("Profile"); 
        }

        public override TypeDatabase GetTypeDatabase()
        => TypeDatabase.Postgres; // Defina o tipo de banco de dados aqui, se necessário
    }
}
