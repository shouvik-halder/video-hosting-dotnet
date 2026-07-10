using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Domain.Aggregates.Project;
using Project.Domain.ValueObjects;
using ProjectAggregate = Project.Domain.Aggregates.Project.Project;


namespace Project.Infrastructure.Persistance.Configurations;

public sealed class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMember>
{
    public void Configure(EntityTypeBuilder<ProjectMember> builder)
    {
        builder.ToTable("project_member");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.ProjectId)
            .HasColumnName("project_id")
            .IsRequired();

        builder.Property(x => x.MemberId)
            .HasColumnName("member_id")
            .IsRequired();

        builder.Property(x => x.Role)
            .HasColumnName("role")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.JoinedAt)
            .HasColumnName("joined_at")
            .IsRequired();

        builder.Property(x => x.RemovedAt)
            .HasColumnName("removed_at")
            .IsRequired(false);

        builder.HasIndex(x => new { x.ProjectId, x.MemberId })
            .IsUnique()
            .HasDatabaseName("IX_project_member_project_id_member_id");
    }
}