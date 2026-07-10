using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Domain.ValueObjects;
using ProjectAggregate = Project.Domain.Aggregates.Project.Project;


namespace Project.Infrastructure.Persistance.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<ProjectAggregate>
{
    public void Configure(EntityTypeBuilder<ProjectAggregate> builder)
    {
        builder.ToTable("project");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
        .ValueGeneratedNever();

        builder.Property(x => x.Name)
        .HasColumnName("name")
        .HasConversion(
            name => name.Value,
            value => ProjectName.Create(value))
        .HasMaxLength(256)
        .IsUnicode(false)
        .IsRequired();

        builder.HasIndex(x => x.Name)
        .IsUnique();

        builder.Property(x => x.Description)
        .HasColumnName("description")
        .HasConversion(
            desc => desc.Value,
            value => ProjectDescription.Create(value))
        .HasMaxLength(512)
        .IsRequired(false);

        builder.Property(x => x.OwnerId)
        .HasColumnName("owner_id")
        .IsRequired();

        builder.HasIndex(x => x.OwnerId)
        .HasDatabaseName("IX_project_owner_id");

        builder.Property(x => x.Status)
        .HasColumnName("status")
        .HasConversion<int>()
        .IsRequired();

        builder.Property(x => x.CreatedAt)
        .HasColumnName("created_at")
        .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired(false);

        builder.Property(x => x.DeletedAt)
            .HasColumnName("deleted_at")
            .IsRequired(false);

        builder.HasMany(x=>x.ProjectMembers)
        .WithOne()
        .HasForeignKey(x => x.ProjectId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x=>x.ProjectMembers)
        .UsePropertyAccessMode(PropertyAccessMode.Field)
        .HasField("_projectMembers");

        builder.Ignore(x => x.DomainEvents);

    }
}