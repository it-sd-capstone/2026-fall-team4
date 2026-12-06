using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventTicketFlow.Migrations
{
    /// <inheritdoc />
    public partial class AddPhotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PhotoId",
                table: "Events",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Photos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Photos", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Photos",
                columns: new[] { "Id", "FileName", "Name" },
                values: new object[,]
                {
                    { 1, "winter-lights-festival.jpg", "Winter Lights Festival" },
                    { 2, "comedy-night.jpg", "Comedy Night" },
                    { 3, "movie-night.jpg", "Movie Night" },
                    { 4, "music-festival.jpg", "Music Festival" },
                    { 5, "tortoise-race.jpg", "Tortoise Race" },
                    { 6, "sandwich-contest.jpg", "Sandwich Contest" },
                    { 7, "card-show.jpg", "Card Show" },
                    { 8, "meet-and-greet.jpg", "Meet and Greet" },
                    { 9, "tech-showdown.jpg", "Tech Showdown" },
                    { 10, "coding-bootcamp.jpg", "Coding Bootcamp" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Events_PhotoId",
                table: "Events",
                column: "PhotoId");

            migrationBuilder.CreateIndex(
                name: "IX_Photos_FileName",
                table: "Photos",
                column: "FileName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Photos_PhotoId",
                table: "Events",
                column: "PhotoId",
                principalTable: "Photos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_Photos_PhotoId",
                table: "Events");

            migrationBuilder.DropTable(
                name: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Events_PhotoId",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "PhotoId",
                table: "Events");
        }
    }
}
