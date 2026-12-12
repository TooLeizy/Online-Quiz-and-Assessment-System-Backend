using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Online_Quiz_and_Assessment_System_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Sprint3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ScoresReleasedAtUtc",
                schema: "dbo",
                table: "QuizAssignments",
                type: "datetime2(3)",
                precision: 3,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "QuizSubmissions",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttemptId = table.Column<int>(type: "int", nullable: false),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    TotalScore = table.Column<int>(type: "int", nullable: false),
                    MaxScore = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuizSubmissions_QuizAttempts_AttemptId",
                        column: x => x.AttemptId,
                        principalSchema: "dbo",
                        principalTable: "QuizAttempts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuizSubmissionQuestionScores",
                schema: "dbo",
                columns: table => new
                {
                    SubmissionId = table.Column<int>(type: "int", nullable: false),
                    AssignmentQuestionId = table.Column<int>(type: "int", nullable: false),
                    AwardedPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizSubmissionQuestionScores", x => new { x.SubmissionId, x.AssignmentQuestionId });
                    table.ForeignKey(
                        name: "FK_QuizSubmissionQuestionScores_AssignmentQuestions_AssignmentQuestionId",
                        column: x => x.AssignmentQuestionId,
                        principalSchema: "dbo",
                        principalTable: "AssignmentQuestions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuizSubmissionQuestionScores_QuizSubmissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalSchema: "dbo",
                        principalTable: "QuizSubmissions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_PersonCode",
                schema: "dbo",
                table: "Users",
                column: "PersonCode",
                unique: true,
                filter: "[PersonCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_QuizSubmissionQuestionScores_AssignmentQuestionId",
                schema: "dbo",
                table: "QuizSubmissionQuestionScores",
                column: "AssignmentQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizSubmissions_AttemptId",
                schema: "dbo",
                table: "QuizSubmissions",
                column: "AttemptId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuizSubmissionQuestionScores",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "QuizSubmissions",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_Users_PersonCode",
                schema: "dbo",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ScoresReleasedAtUtc",
                schema: "dbo",
                table: "QuizAssignments");
        }
    }
}
