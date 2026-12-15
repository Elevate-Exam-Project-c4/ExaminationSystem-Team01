using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Migrations
{
    /// <inheritdoc />
    public partial class fixForiegnKey_AttemptChioce : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_Id",
                table: "AttemptQuestionChoices");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestions",
                columns: new[] { "AttemptId", "QuestionId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestionChoices",
                columns: new[] { "AttemptId", "QuestionId" },
                principalTable: "AttemptQuestions",
                principalColumns: new[] { "AttemptId", "QuestionId" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestions");

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_Id",
                table: "AttemptQuestionChoices",
                column: "Id",
                principalTable: "AttemptQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
