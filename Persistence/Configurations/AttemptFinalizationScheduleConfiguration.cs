using exam_system.Domain.Entities.Examination_Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public class AttemptFinalizationScheduleConfiguration : BaseEntityConfiguration<AttemptFinalizationSchedule>
    {
        public override void Configure(EntityTypeBuilder<AttemptFinalizationSchedule> builder)
        {
            base.Configure(builder);

            builder.ToTable("AttemptFinalizationSchedules");

            builder.Property(s => s.DueAt).IsRequired();

            builder.HasOne(s => s.Attempt)
                   .WithOne(a => a.FinalizationSchedule)
                   .HasForeignKey<AttemptFinalizationSchedule>(s => s.AttemptId)
                   .IsRequired();

            builder.HasIndex(s => s.AttemptId)
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0")
                   .HasDatabaseName("UX_AttemptFinalizationSchedules_AttemptId");

            // The workers scan due rows oldest first
            builder.HasIndex(s => s.DueAt).HasDatabaseName("IX_AttemptFinalizationSchedules_DueAt");
        }
    }
}