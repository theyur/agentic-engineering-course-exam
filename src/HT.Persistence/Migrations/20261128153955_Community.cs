using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HT.Persistence.Migrations
{
    /// <summary>
    /// Slice 9 (data-model.md "Tables", research R-01): consent, the kept public display name and its key on
    /// <c>AspNetUsers</c>. Every existing account gets <c>TakesPartInCommunity = 0</c> from the default and no name. The
    /// filtered unique index on the key keeps one account per name, ignoring case, also for a former participant.
    /// <c>Down</c> drops the index, then the three columns; it loses every public display name, so it is valid only
    /// before anyone has opted in. Internal, as ADR 0010 keeps the migration.
    /// </summary>
    internal partial class Community : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PublicDisplayName",
                table: "AspNetUsers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublicDisplayNameKey",
                table: "AspNetUsers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                collation: "Latin1_General_100_BIN2");

            migrationBuilder.AddColumn<bool>(
                name: "TakesPartInCommunity",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_PublicDisplayNameKey",
                table: "AspNetUsers",
                column: "PublicDisplayNameKey",
                unique: true,
                filter: "[PublicDisplayNameKey] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_PublicDisplayNameKey",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PublicDisplayName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PublicDisplayNameKey",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TakesPartInCommunity",
                table: "AspNetUsers");
        }
    }
}
