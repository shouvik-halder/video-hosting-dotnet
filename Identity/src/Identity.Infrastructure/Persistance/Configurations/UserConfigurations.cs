using Identity.Domain.Aggregates.User;
using Identity.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
       public void Configure(EntityTypeBuilder<User> builder)
       {
              builder.ToTable("users");

              builder.HasKey(x => x.Id);

              builder.Property(x => x.Id)
                  .ValueGeneratedNever();

              builder.Property(x => x.Email)
                  .HasColumnName("email")
                  .HasConversion(
                      email => email.Value,
                      value => Email.Create(value))
                  .HasMaxLength(320)
                  .IsUnicode(false)
                  .IsRequired();

              builder.HasIndex(x => x.Email)
                  .IsUnique();

              builder.Property(x => x.PasswordHash)
                  .HasColumnName("password_hash")
                  .HasConversion(
                      hash => hash.Value,
                      value => PasswordHash.Create(value))
                  .HasMaxLength(60)
                  .IsUnicode(false)
                  .IsRequired();

              builder.Property(x => x.FirstName)
                  .HasColumnName("first_name")
                  .HasConversion(
                      name => name.Value,
                      value => PersonName.Create(value))
                  .HasMaxLength(100)
                  .IsRequired();

              builder.Property(x => x.LastName)
                  .HasColumnName("last_name")
                  .HasConversion(
                      name => name.Value,
                      value => PersonName.Create(value))
                  .HasMaxLength(100)
                  .IsRequired();

              builder.Property(x => x.Status)
                  .HasColumnName("status")
                  .HasConversion<int>();

              builder.Ignore(x => x.DomainEvents);
       }
}