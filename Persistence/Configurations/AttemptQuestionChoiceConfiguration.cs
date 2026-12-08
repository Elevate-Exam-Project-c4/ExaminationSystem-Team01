using exam_system.Domain.Entities.Examination_Assessment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public class AttemptQuestionChoiceConfiguration : BaseEntityConfiguration<AttemptQuestionChoice>
    {
        public override void Configure(EntityTypeBuilder<AttemptQuestionChoice> builder)
        {
            base.Configure(builder);
            builder.ToTable("AttemptQuestionChoices");
            builder.HasIndex(aqc => new { aqc.AttemptId, aqc.QuestionId, aqc.ChoiceId }).IsUnique();

            builder.Property(aqc => aqc.Text).IsRequired().HasMaxLength(500);
            builder.Property(aqc => aqc.IsCorrect).IsRequired();
            builder.Property(aqc => aqc.OrderIndex).IsRequired();

            // Composite FK to the snapshot question.
            builder.HasOne(aqc => aqc.AttemptQuestion)
                   .WithMany(q => q.AttemptQuestionChoices)
                   .HasForeignKey(aqc => new { aqc.AttemptId, aqc.QuestionId })
                   .HasPrincipalKey(aq => new { aq.AttemptId, aq.QuestionId });

            builder.HasOne(aqc => aqc.Choice)
                   .WithMany(c => c.AttemptQuestionChoices)
                   .HasForeignKey(aqc => aqc.ChoiceId);

            builder.HasIndex(aqc => new { aqc.AttemptId, aqc.QuestionId, aqc.OrderIndex }).IsUnique();
        }
    }
}
