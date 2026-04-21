
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDayJokesApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLikesField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Likes",
                table: "jocks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Likes",
                table: "jocks");
        }
    }
}
