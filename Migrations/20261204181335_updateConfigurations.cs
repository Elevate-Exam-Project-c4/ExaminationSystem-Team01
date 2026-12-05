using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Migrations
{
    /// <inheritdoc />
    public partial class updateConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestionChoices_AttemptId_QuestionId_SelectedChoiceId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QuizQuestions",
                table: "QuizQuestions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QuestionChoices",
                table: "QuestionChoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttemptQuestions",
                table: "AttemptQuestions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttemptQuestionChoices",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_AttemptId_QuestionId_SelectedChoiceId",
                table: "AttemptAnswers");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "QuizQuestions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "QuestionChoices",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "AttemptQuestions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "AttemptQuestions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "AttemptQuestions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AttemptQuestions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "AttemptQuestionChoices",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "AttemptQuestionChoices",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                table: "AttemptQuestionChoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AttemptQuestionChoices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SelectedChoiceAttemptId",
                table: "AttemptAnswers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SelectedChoiceChoiceId",
                table: "AttemptAnswers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SelectedChoiceQuestionId",
                table: "AttemptAnswers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_QuizQuestions",
                table: "QuizQuestions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_QuestionChoices",
                table: "QuestionChoices",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttemptQuestions",
                table: "AttemptQuestions",
                column: "Id");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_AttemptQuestionChoices_AttemptId_QuestionId_ChoiceId",
                table: "AttemptQuestionChoices",
                columns: new[] { "AttemptId", "QuestionId", "ChoiceId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttemptQuestionChoices",
                table: "AttemptQuestionChoices",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_QuizQuestions_QuizId_QuestionId",
                table: "QuizQuestions",
                columns: new[] { "QuizId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestionChoices_QuestionId_ChoiceId",
                table: "QuestionChoices",
                columns: new[] { "QuestionId", "ChoiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestions",
                columns: new[] { "AttemptId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestionChoices_AttemptId_QuestionId_ChoiceId",
                table: "AttemptQuestionChoices",
                columns: new[] { "AttemptId", "QuestionId", "ChoiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_SelectedChoiceAttemptId_SelectedChoiceQuestionId_SelectedChoiceChoiceId",
                table: "AttemptAnswers",
                columns: new[] { "SelectedChoiceAttemptId", "SelectedChoiceQuestionId", "SelectedChoiceChoiceId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestionChoices_SelectedChoiceAttemptId_SelectedChoiceQuestionId_SelectedChoiceChoiceId",
                table: "AttemptAnswers",
                columns: new[] { "SelectedChoiceAttemptId", "SelectedChoiceQuestionId", "SelectedChoiceChoiceId" },
                principalTable: "AttemptQuestionChoices",
                principalColumns: new[] { "AttemptId", "QuestionId", "ChoiceId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestions_Id",
                table: "AttemptAnswers",
                column: "Id",
                principalTable: "AttemptQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_Id",
                table: "AttemptQuestionChoices",
                column: "Id",
                principalTable: "AttemptQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestionChoices_SelectedChoiceAttemptId_SelectedChoiceQuestionId_SelectedChoiceChoiceId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestions_Id",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_Id",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QuizQuestions",
                table: "QuizQuestions");

            migrationBuilder.DropIndex(
                name: "IX_QuizQuestions_QuizId_QuestionId",
                table: "QuizQuestions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_QuestionChoices",
                table: "QuestionChoices");

            migrationBuilder.DropIndex(
                name: "IX_QuestionChoices_QuestionId_ChoiceId",
                table: "QuestionChoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttemptQuestions",
                table: "AttemptQuestions");

            migrationBuilder.DropIndex(
                name: "IX_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestions");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_AttemptQuestionChoices_AttemptId_QuestionId_ChoiceId",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttemptQuestionChoices",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropIndex(
                name: "IX_AttemptQuestionChoices_AttemptId_QuestionId_ChoiceId",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_SelectedChoiceAttemptId_SelectedChoiceQuestionId_SelectedChoiceChoiceId",
                table: "AttemptAnswers");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "QuizQuestions");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "QuestionChoices");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "AttemptQuestions");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "AttemptQuestions");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "AttemptQuestions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AttemptQuestions");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AttemptQuestionChoices");

            migrationBuilder.DropColumn(
                name: "SelectedChoiceAttemptId",
                table: "AttemptAnswers");

            migrationBuilder.DropColumn(
                name: "SelectedChoiceChoiceId",
                table: "AttemptAnswers");

            migrationBuilder.DropColumn(
                name: "SelectedChoiceQuestionId",
                table: "AttemptAnswers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_QuizQuestions",
                table: "QuizQuestions",
                columns: new[] { "QuizId", "QuestionId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_QuestionChoices",
                table: "QuestionChoices",
                columns: new[] { "QuestionId", "ChoiceId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttemptQuestions",
                table: "AttemptQuestions",
                columns: new[] { "AttemptId", "QuestionId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttemptQuestionChoices",
                table: "AttemptQuestionChoices",
                columns: new[] { "AttemptId", "QuestionId", "ChoiceId" });

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_AttemptId_QuestionId_SelectedChoiceId",
                table: "AttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId", "SelectedChoiceId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestionChoices_AttemptId_QuestionId_SelectedChoiceId",
                table: "AttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId", "SelectedChoiceId" },
                principalTable: "AttemptQuestionChoices",
                principalColumns: new[] { "AttemptId", "QuestionId", "ChoiceId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId" },
                principalTable: "AttemptQuestions",
                principalColumns: new[] { "AttemptId", "QuestionId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptQuestionChoices_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptQuestionChoices",
                columns: new[] { "AttemptId", "QuestionId" },
                principalTable: "AttemptQuestions",
                principalColumns: new[] { "AttemptId", "QuestionId" },
                onDelete: ReferentialAction.Restrict);
        }
    }
}
