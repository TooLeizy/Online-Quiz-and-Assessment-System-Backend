using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Online_Quiz_and_Assessment_System_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Sprint1and2Create : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Role = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    PersonCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Classes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerTeacherId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classes_Users_OwnerTeacherId",
                        column: x => x.OwnerTeacherId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerTeacherId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Users_OwnerTeacherId",
                        column: x => x.OwnerTeacherId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Quizzes",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerTeacherId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    TimeLimitMinutes = table.Column<int>(type: "int", nullable: true),
                    SubmissionDeadlineUtc = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quizzes_Users_OwnerTeacherId",
                        column: x => x.OwnerTeacherId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClassMembers",
                schema: "dbo",
                columns: table => new
                {
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    StudentUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassMembers", x => new { x.ClassId, x.StudentUserId });
                    table.ForeignKey(
                        name: "FK_ClassMembers_Classes_ClassId",
                        column: x => x.ClassId,
                        principalSchema: "dbo",
                        principalTable: "Classes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClassMembers_Users_StudentUserId",
                        column: x => x.StudentUserId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuestionOptions",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionOptions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalSchema: "dbo",
                        principalTable: "Questions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuizAssignments",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuizId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    OwnerTeacherId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    TimeLimitMinutes = table.Column<int>(type: "int", nullable: false),
                    SubmissionDeadlineUtc = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuizAssignments_Classes_ClassId",
                        column: x => x.ClassId,
                        principalSchema: "dbo",
                        principalTable: "Classes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuizAssignments_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalSchema: "dbo",
                        principalTable: "Quizzes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuizAssignments_Users_OwnerTeacherId",
                        column: x => x.OwnerTeacherId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuizQuestions",
                schema: "dbo",
                columns: table => new
                {
                    QuizId = table.Column<int>(type: "int", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizQuestions", x => new { x.QuizId, x.QuestionId });
                    table.ForeignKey(
                        name: "FK_QuizQuestions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalSchema: "dbo",
                        principalTable: "Questions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuizQuestions_Quizzes_QuizId",
                        column: x => x.QuizId,
                        principalSchema: "dbo",
                        principalTable: "Quizzes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AssignmentQuestions",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentId = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignmentQuestions", x => x.Id);
                    table.UniqueConstraint("AK_AssignmentQuestions_AssignmentId_Id", x => new { x.AssignmentId, x.Id });
                    table.ForeignKey(
                        name: "FK_AssignmentQuestions_QuizAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalSchema: "dbo",
                        principalTable: "QuizAssignments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuizAssignmentStudents",
                schema: "dbo",
                columns: table => new
                {
                    AssignmentId = table.Column<int>(type: "int", nullable: false),
                    StudentUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizAssignmentStudents", x => new { x.AssignmentId, x.StudentUserId });
                    table.ForeignKey(
                        name: "FK_QuizAssignmentStudents_QuizAssignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalSchema: "dbo",
                        principalTable: "QuizAssignments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_QuizAssignmentStudents_Users_StudentUserId",
                        column: x => x.StudentUserId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AssignmentOptions",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentQuestionId = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignmentOptions", x => x.Id);
                    table.UniqueConstraint("AK_AssignmentOptions_AssignmentQuestionId_Id", x => new { x.AssignmentQuestionId, x.Id });
                    table.ForeignKey(
                        name: "FK_AssignmentOptions_AssignmentQuestions_AssignmentQuestionId",
                        column: x => x.AssignmentQuestionId,
                        principalSchema: "dbo",
                        principalTable: "AssignmentQuestions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "QuizAttempts",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssignmentId = table.Column<int>(type: "int", nullable: false),
                    StudentUserId = table.Column<int>(type: "int", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizAttempts", x => x.Id);
                    table.UniqueConstraint("AK_QuizAttempts_AssignmentId_Id", x => new { x.AssignmentId, x.Id });
                    table.ForeignKey(
                        name: "FK_QuizAttempts_QuizAssignmentStudents_AssignmentId_StudentUserId",
                        columns: x => new { x.AssignmentId, x.StudentUserId },
                        principalSchema: "dbo",
                        principalTable: "QuizAssignmentStudents",
                        principalColumns: new[] { "AssignmentId", "StudentUserId" });
                });

            migrationBuilder.CreateTable(
                name: "AttemptAnswerOptions",
                schema: "dbo",
                columns: table => new
                {
                    AttemptId = table.Column<int>(type: "int", nullable: false),
                    AssignmentQuestionId = table.Column<int>(type: "int", nullable: false),
                    AssignmentOptionId = table.Column<int>(type: "int", nullable: false),
                    AssignmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttemptAnswerOptions", x => new { x.AttemptId, x.AssignmentQuestionId, x.AssignmentOptionId });
                    table.ForeignKey(
                        name: "FK_AttemptAnswerOptions_AssignmentOptions_AssignmentQuestionId_AssignmentOptionId",
                        columns: x => new { x.AssignmentQuestionId, x.AssignmentOptionId },
                        principalSchema: "dbo",
                        principalTable: "AssignmentOptions",
                        principalColumns: new[] { "AssignmentQuestionId", "Id" });
                    table.ForeignKey(
                        name: "FK_AttemptAnswerOptions_AssignmentQuestions_AssignmentId_AssignmentQuestionId",
                        columns: x => new { x.AssignmentId, x.AssignmentQuestionId },
                        principalSchema: "dbo",
                        principalTable: "AssignmentQuestions",
                        principalColumns: new[] { "AssignmentId", "Id" });
                    table.ForeignKey(
                        name: "FK_AttemptAnswerOptions_QuizAttempts_AssignmentId_AttemptId",
                        columns: x => new { x.AssignmentId, x.AttemptId },
                        principalSchema: "dbo",
                        principalTable: "QuizAttempts",
                        principalColumns: new[] { "AssignmentId", "Id" });
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentOptions_AssignmentQuestionId_Position",
                schema: "dbo",
                table: "AssignmentOptions",
                columns: new[] { "AssignmentQuestionId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentQuestions_AssignmentId_Position",
                schema: "dbo",
                table: "AssignmentQuestions",
                columns: new[] { "AssignmentId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswerOptions_AssignmentId_AssignmentQuestionId",
                schema: "dbo",
                table: "AttemptAnswerOptions",
                columns: new[] { "AssignmentId", "AssignmentQuestionId" });

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswerOptions_AssignmentId_AttemptId",
                schema: "dbo",
                table: "AttemptAnswerOptions",
                columns: new[] { "AssignmentId", "AttemptId" });

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswerOptions_AssignmentQuestionId_AssignmentOptionId",
                schema: "dbo",
                table: "AttemptAnswerOptions",
                columns: new[] { "AssignmentQuestionId", "AssignmentOptionId" });

            migrationBuilder.CreateIndex(
                name: "IX_Classes_OwnerTeacherId",
                schema: "dbo",
                table: "Classes",
                column: "OwnerTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassMembers_StudentUserId",
                schema: "dbo",
                table: "ClassMembers",
                column: "StudentUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionOptions_QuestionId",
                schema: "dbo",
                table: "QuestionOptions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_OwnerTeacherId",
                schema: "dbo",
                table: "Questions",
                column: "OwnerTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAssignments_ClassId",
                schema: "dbo",
                table: "QuizAssignments",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAssignments_OwnerTeacherId",
                schema: "dbo",
                table: "QuizAssignments",
                column: "OwnerTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAssignments_QuizId",
                schema: "dbo",
                table: "QuizAssignments",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAssignmentStudents_StudentUserId",
                schema: "dbo",
                table: "QuizAssignmentStudents",
                column: "StudentUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_AssignmentId_StudentUserId",
                schema: "dbo",
                table: "QuizAttempts",
                columns: new[] { "AssignmentId", "StudentUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuizQuestions_QuestionId",
                schema: "dbo",
                table: "QuizQuestions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_OwnerTeacherId",
                schema: "dbo",
                table: "Quizzes",
                column: "OwnerTeacherId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttemptAnswerOptions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ClassMembers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "QuestionOptions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "QuizQuestions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "AssignmentOptions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "QuizAttempts",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Questions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "AssignmentQuestions",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "QuizAssignmentStudents",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "QuizAssignments",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Classes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Quizzes",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "dbo");
        }
    }
}
