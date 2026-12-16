using Microsoft.EntityFrameworkCore;
using Thon.Storage.Configurations;
using Thon.Storage.Entities;

namespace Thon.Storage;

internal class DatabaseContext : DbContext
{
    public DbSet<UserAdminEntity> AdminUsers => Set<UserAdminEntity>();

    public DbSet<UserAdminAuthEntity> AdminUserAuths => Set<UserAdminAuthEntity>();

    public DbSet<ApiTokenEntity> ApiTokens => Set<ApiTokenEntity>();

    public DbSet<InstitutionEntity> Institutions => Set<InstitutionEntity>();

    public DbSet<UserInstitutionEntity> InstitutionUsers => Set<UserInstitutionEntity>();

    public DbSet<UserInstitutionAuthEntity> InstitutionUserAuths => Set<UserInstitutionAuthEntity>();

    public DbSet<FacultyEntity> Faculties => Set<FacultyEntity>();

    public DbSet<GroupEntity> Groups => Set<GroupEntity>();

    public DbSet<StudentEntity> Students => Set<StudentEntity>();

    public DbSet<StudentApprovedEntity> StudentsApproved => Set<StudentApprovedEntity>();

    public DbSet<StudentRequestInstitutionEntity> StudentRequestInstitutions => Set<StudentRequestInstitutionEntity>();

    public DbSet<StudentRequestInstitutionFacultyEntity> StudentRequestInstitutionsFaculties => Set<StudentRequestInstitutionFacultyEntity>();

    public DbSet<StudentRequestInstitutionFacultyGroupEntity> StudentRequestInstitutionFacultyGroups => Set<StudentRequestInstitutionFacultyGroupEntity>();

    public DbSet<SubjectEntity> Subjects => Set<SubjectEntity>();

    public DbSet<GroupSubjectEntity> GroupSubjects => Set<GroupSubjectEntity>();

    public DbSet<ScheduleLessonEntity> ScheduleLessons => Set<ScheduleLessonEntity>();

    public DbSet<AssignmentCompletionEntity> AssignmentCompletions => Set<AssignmentCompletionEntity>();

    public DbSet<AssignmentReminderEntity> AssignmentReminders => Set<AssignmentReminderEntity>();

    public DbSet<AssignmentEntity> Assignments => Set<AssignmentEntity>();

    public DatabaseContext(DbContextOptions<DatabaseContext> options): base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var completions = modelBuilder.Entity<AssignmentCompletionEntity>();
        completions.HasKey(x => new { x.StudentId, x.AssignmentId });
        completions.HasOne<StudentEntity>().WithMany().HasForeignKey(x => x.StudentId);
        completions.HasOne<AssignmentEntity>().WithMany().HasForeignKey(x => x.AssignmentId);

        var reminders = modelBuilder.Entity<AssignmentReminderEntity>();
        reminders.HasKey(x => new { x.AssignmentId, x.StudentId, x.Webhook });
        reminders.HasOne<StudentEntity>().WithMany().HasForeignKey(x => x.StudentId);
        reminders.HasOne<AssignmentEntity>().WithMany().HasForeignKey(x => x.AssignmentId);

        var assignments = modelBuilder.Entity<AssignmentEntity>();
        assignments.HasOne<GroupSubjectEntity>().WithMany().HasForeignKey(x => x.GroupSubjectId);
        assignments.HasIndex(x => x.Deadline);
        assignments.HasIndex(x => new { x.GroupSubjectId, x.Deadline });

        modelBuilder.ApplyConfiguration<ApiTokenEntity>(new ApiTokenEntityConfiguration());

        modelBuilder.ApplyConfiguration<UserAdminEntity>(new UserAdminEntityConfiguration());
        modelBuilder.ApplyConfiguration<UserAdminAuthEntity>(new UserAdminAuthEntityConfiguration());

        modelBuilder.ApplyConfiguration<InstitutionEntity>(new InstitutionEntityConfiguration());
        modelBuilder.ApplyConfiguration<FacultyEntity>(new FacultyEntityConfiguration());
        modelBuilder.ApplyConfiguration<GroupEntity>(new GroupEntityConfiguration());
        
        modelBuilder.ApplyConfiguration<SubjectEntity>(new SubjectEntityConfiguration());
        modelBuilder.ApplyConfiguration<GroupSubjectEntity>(new GroupSubjectEntityConfiguration());
        modelBuilder.ApplyConfiguration<ScheduleLessonEntity>(new ScheduleLessonEntityConfiguration());

        modelBuilder.ApplyConfiguration<UserInstitutionEntity>(new UserInstitutionEntityConfiguration());
        modelBuilder.ApplyConfiguration<UserInstitutionAuthEntity>(new UserInstitutionAuthEntityConfiguration());

        modelBuilder.ApplyConfiguration<StudentEntity>(new StudentEntityConfiguration());
        modelBuilder.ApplyConfiguration<StudentRequestInstitutionEntity>(new StudentRequestInstitutionEntityConfiguration());
        modelBuilder.ApplyConfiguration<StudentRequestInstitutionFacultyEntity>(new StudentRequestInstitutionFacultyEntityConfiguration());
        modelBuilder.ApplyConfiguration<StudentRequestInstitutionFacultyGroupEntity>(new StudentRequestInstitutionFacultyGroupEntityConfiguration());
        modelBuilder.ApplyConfiguration<StudentApprovedEntity>(new StudentApprovedEntityConfiguration());
    }
}
