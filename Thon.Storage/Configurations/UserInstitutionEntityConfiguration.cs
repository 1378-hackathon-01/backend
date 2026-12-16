using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Thon.Storage.Entities;

namespace Thon.Storage.Configurations;

internal class UserInstitutionEntityConfiguration : BaseInstitutionModelEntityConfiguration<UserInstitutionEntity>, IEntityTypeConfiguration<UserInstitutionEntity>
{
    public new void Configure(EntityTypeBuilder<UserInstitutionEntity> builder)
    {
        base.Configure(builder);

        builder.HasIndex(x => x.StudentId).IsUnique().HasDatabaseName("ux_headman_student");
        builder.HasOne<StudentApprovedEntity>().WithMany()
            .HasForeignKey(x => new { x.StudentId, x.GroupId })
            .HasPrincipalKey(x => new { x.StudentId, x.GroupId })
            .HasConstraintName("fk_headman_approval")
            .OnDelete(DeleteBehavior.Cascade);

        // Староста удаляется вместе со своей группой
        builder
            .HasOne<GroupEntity>()
            .WithMany()
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => x.GroupId);
    }
}
