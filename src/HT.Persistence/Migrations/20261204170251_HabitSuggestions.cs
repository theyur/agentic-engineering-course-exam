using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HT.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HabitSuggestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "HabitSuggestionOrder");

            migrationBuilder.CreateTable(
                name: "HabitSuggestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomHabitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: false),
                    Intent = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: false),
                    Icon = table.Column<string>(type: "varchar(32)", unicode: false, maxLength: 32, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SentAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SentOrder = table.Column<long>(type: "bigint", nullable: false),
                    State = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: false),
                    DecidedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DecidedOrder = table.Column<long>(type: "bigint", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HabitSuggestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HabitSuggestions_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HabitSuggestions_CustomHabits_CustomHabitId",
                        column: x => x.CustomHabitId,
                        principalTable: "CustomHabits",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_HabitSuggestions_CustomHabitId_Waiting",
                table: "HabitSuggestions",
                column: "CustomHabitId",
                unique: true,
                filter: "[State] = 'Waiting'");

            migrationBuilder.CreateIndex(
                name: "IX_HabitSuggestions_OwnerId_CustomHabitId",
                table: "HabitSuggestions",
                columns: new[] { "OwnerId", "CustomHabitId" });

            migrationBuilder.CreateIndex(
                name: "IX_HabitSuggestions_State_SentOrder",
                table: "HabitSuggestions",
                columns: new[] { "State", "SentOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HabitSuggestions");

            migrationBuilder.DropSequence(
                name: "HabitSuggestionOrder");
        }
    }
}
