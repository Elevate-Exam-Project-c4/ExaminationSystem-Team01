using exam_system.Domain.Common;
using exam_system.Domain.Entities.ContentManagement;
using exam_system.Domain.Entities.Enroll;
using exam_system.Domain.Entities.Examination_Assessment;
using exam_system.Domain.Entities.Identity;
using exam_system.Persistence.Configurations.Extenstions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Security.Claims;

namespace exam_system.Persistence.Context;

public class AppDbContext( DbContextOptions<AppDbContext> options,IHttpContextAccessor httpContextAccessor) : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Diploma> Diplomas { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
    public DbSet<Quiz> Quizzes { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Choice> Choices { get; set; }
    public DbSet<QuestionChoice> QuestionChoices { get; set; }
    public DbSet<QuizQuestion> QuizQuestions { get; set; }
    public DbSet<QuizAttempt> QuizAttempts { get; set; }
    public DbSet<AttemptQuestion> AttemptQuestions { get; set; }
    public DbSet<AttemptQuestionChoice> AttemptQuestionChoices { get; set; }
    public DbSet<AttemptAnswer> AttemptAnswers { get; set; }
    public DbSet<AttemptFinalizationSchedule> AttemptFinalizationSchedules { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.UseRestrictDeleteBehavior();   // after the configurations are applied
        modelBuilder.ApplySoftDeleteFilter();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditAndSoftDelete();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditAndSoftDelete();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private string CurrentUserId => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";   // seed / background jobs / no request for now

    private void ApplyAuditAndSoftDelete()
    {
        var now = DateTime.UtcNow;
        var user = CurrentUserId;

  
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>().ToList())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreatedAt == default)
                        entry.Entity.CreatedAt = now;

                    if (string.IsNullOrEmpty(entry.Entity.CreatedBy))
                        entry.Entity.CreatedBy = user;

                    entry.Entity.UpdatedAt = entry.Entity.CreatedAt;
                    entry.Entity.UpdatedBy = entry.Entity.CreatedBy;
                    break;

                case EntityState.Modified:
                    MarkUpdated(entry, now, user);
                    break;

                case EntityState.Deleted when entry.Entity is SoftDeletableEntity softDeletable:
                    entry.State = EntityState.Modified;
                    softDeletable.IsDeleted = true;
                    softDeletable.DeletedAt = now;
                    softDeletable.DeletedBy = user;
                    MarkUpdated(entry, now, user);
                    break;
            }
        }
    }

    private static void MarkUpdated(EntityEntry<AuditableEntity> entry, DateTime now, string user)
    {
        entry.Entity.UpdatedAt = now;
        entry.Entity.UpdatedBy = user;

        entry.Property(e => e.CreatedAt).IsModified = false;
        entry.Property(e => e.CreatedBy).IsModified = false;
    }
}