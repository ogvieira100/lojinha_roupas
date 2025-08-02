using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models;

namespace System.Domain.Mapping
{
    public class ApplicationUserMapping : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("Users");

            builder.Property(u => u.DateCreated)
                  .HasColumnName("DateCreated")
                  .HasColumnType("timestamp without time zone") /*para o postgres*/
                  .IsRequired();

            builder.Property(u => u.IdUserInserted)
                   .HasColumnName("IdUserInserted")
                   .IsRequired();

            builder.Property(u => u.Active)
                   .HasColumnName("Active")
                   .IsRequired();


            builder.Property(u => u.IdUserUpdated)
                    .HasColumnName("IdUserUpdated")
                    .IsRequired(false);

            builder.Property(u => u.DateUpdated)
                    .HasColumnName("DateUpdated")
                    .HasColumnType("timestamp without time zone") /*para o postgres*/
                    .IsRequired(false);

            builder.Property(u => u.IdUserDeleted)
                  .HasColumnName("IdUserDeleted")
                  .IsRequired(false);

            builder.Property(u => u.DateDeleted)
                  .HasColumnName("DateDeleted")
                  .HasColumnType("timestamp without time zone") /*para o postgres*/
                  .IsRequired(false);


            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("Name");


            builder.Property(u => u.BirthDate)
                .IsRequired()
                .HasColumnType("timestamp without time zone") /*para o postgres*/
                .HasColumnName("BirthDate");

        }
    }
}
