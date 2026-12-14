using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Online_Quiz_and_Assessment_System_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Sprint4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TopicId",
                schema: "dbo",
                table: "Questions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "QuestionTopics",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerTeacherId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionTopics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionTopics_Users_OwnerTeacherId",
                        column: x => x.OwnerTeacherId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Questions_TopicId",
                schema: "dbo",
                table: "Questions",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionTopics_OwnerTeacherId_Name",
                schema: "dbo",
                table: "QuestionTopics",
                columns: new[] { "OwnerTeacherId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Questions_QuestionTopics_TopicId",
                schema: "dbo",
                table: "Questions",
                column: "TopicId",
                principalSchema: "dbo",
                principalTable: "QuestionTopics",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Questions_QuestionTopics_TopicId",
                schema: "dbo",
                table: "Questions");

            migrationBuilder.DropTable(
                name: "QuestionTopics",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_Questions_TopicId",
                schema: "dbo",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "TopicId",
                schema: "dbo",
                table: "Questions");
        }
    }
}
