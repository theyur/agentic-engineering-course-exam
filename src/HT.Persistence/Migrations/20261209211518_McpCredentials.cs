using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HT.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class McpCredentials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "McpTokenExpiresAt",
                table: "AspNetUsers",
                type: "datetimeoffset(7)",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "McpTokenIssuedAt",
                table: "AspNetUsers",
                type: "datetimeoffset(7)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "McpTokenVerifier",
                table: "AspNetUsers",
                type: "binary(32)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_McpTokenVerifier",
                table: "AspNetUsers",
                column: "McpTokenVerifier",
                unique: true,
                filter: "[McpTokenVerifier] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AspNetUsers_McpTokenSlot",
                table: "AspNetUsers",
                sql: "([McpTokenVerifier] IS NULL AND [McpTokenIssuedAt] IS NULL AND [McpTokenExpiresAt] IS NULL) OR ([McpTokenVerifier] IS NOT NULL AND [McpTokenIssuedAt] IS NOT NULL AND [McpTokenExpiresAt] IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_McpTokenVerifier",
                table: "AspNetUsers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_AspNetUsers_McpTokenSlot",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "McpTokenExpiresAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "McpTokenIssuedAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "McpTokenVerifier",
                table: "AspNetUsers");
        }
    }
}
