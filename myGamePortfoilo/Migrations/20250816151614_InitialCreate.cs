using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace myGamePortfoilo.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    GameUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GitHubUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TechnologiesJson = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ScreenshotsJson = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PlayCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameScores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GameId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    PlayTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    PlayedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameScores_Games_GameId",
                        column: x => x.GameId,
                        principalTable: "Games",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameScores_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "Category", "CreatedDate", "Description", "GameUrl", "GitHubUrl", "ImageUrl", "IsActive", "PlayCount", "ScreenshotsJson", "ShortDescription", "Status", "TechnologiesJson", "Title" },
                values: new object[,]
                {
                    { 1, "Action", new DateTime(2025, 2, 16, 15, 16, 13, 74, DateTimeKind.Utc).AddTicks(6886), "Uzayın derinliklerinde düşmanlarla savaşırken kaynaklarını yönet ve galaksiyi keşfet. Bu oyun Unity motoru kullanılarak geliştirilmiş olup, 3D grafikleri ve etkileyici ses efektleri ile oyuncuları uzayın derinliklerine götürüyor.", "https://example.com/space-adventure", "https://github.com/yourname/space-adventure", "/images/games/space-adventure.jpg", true, 150, "[\"/images/games/space1.jpg\", \"/images/games/space2.jpg\", \"/images/games/space3.jpg\"]", "Uzayda geçen aksiyon dolu bir macera oyunu", 1, "[\"Unity\", \"C#\", \"Blender\"]", "Space Adventure" },
                    { 2, "Puzzle", new DateTime(2025, 5, 16, 15, 16, 13, 74, DateTimeKind.Utc).AddTicks(8046), "Farklı zorluk seviyelerinde 100'den fazla bulmaca ile beyninizi çalıştırın. Web tabanlı bu oyun HTML5 Canvas kullanılarak geliştirilmiş ve tüm cihazlarda sorunsuz çalışmaktadır.", null, "https://github.com/yourname/puzzle-master", "/images/games/puzzle-master.jpg", true, 89, "[\"/images/games/puzzle1.jpg\", \"/images/games/puzzle2.jpg\"]", "Zeka oyunu severlere özel bulmaca koleksiyonu", 0, "[\"HTML5\", \"JavaScript\", \"CSS3\", \"Canvas API\"]", "Puzzle Master" },
                    { 3, "Racing", new DateTime(2025, 7, 16, 15, 16, 13, 74, DateTimeKind.Utc).AddTicks(8059), "Farklı pistlerde, çeşitli arabalarla yarış. Arkadaşlarınla rekabet et! Unreal Engine 5 kullanılarak geliştirilmiş bu oyun, gerçekçi fizik motoru ve muhteşem grafikler sunuyor.", null, null, "/images/games/racing-fever.jpg", true, 45, "[\"/images/games/racing1.jpg\", \"/images/games/racing2.jpg\", \"/images/games/racing3.jpg\"]", "Hızlı ve rekabetçi araba yarışı oyunu", 3, "[\"Unreal Engine 5\", \"C++\", \"Blueprint\"]", "Racing Fever" },
                    { 4, "Strategy", new DateTime(2025, 4, 16, 15, 16, 13, 74, DateTimeKind.Utc).AddTicks(8065), "Düşman dalgalarına karşı kulelerini stratejik olarak yerleştir ve üssünü savun.", null, null, "/images/games/tower-defense.jpg", true, 234, "[\"/images/games/tower1.jpg\", \"/images/games/tower2.jpg\"]", "Stratejik kule savunma oyunu", 1, "[\"Godot\", \"GDScript\", \"Aseprite\"]", "Tower Defense Pro" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedDate", "Email", "FirstName", "IsActive", "LastLoginDate", "LastName", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 16, 15, 16, 13, 73, DateTimeKind.Utc).AddTicks(3580), "admin@mygameportfolio.com", "Admin", true, null, "User", "xtyqzhhzJyhAXIuvGqWpywk32U1YMyaRgvtDYHnMw7o=", 1, "admin" },
                    { 2, new DateTime(2025, 8, 16, 15, 16, 13, 73, DateTimeKind.Utc).AddTicks(4746), "test@mygameportfolio.com", "Test", true, null, "User", "fRIknd4V9yYgWMK45vQBx8+XeqrzgZKgwermTLj3Gjc=", 0, "testuser" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Games_Category",
                table: "Games",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Games_IsActive",
                table: "Games",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Games_Status",
                table: "Games",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_GameScores_GameId_UserId_PlayedDate",
                table: "GameScores",
                columns: new[] { "GameId", "UserId", "PlayedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_GameScores_UserId",
                table: "GameScores",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameScores");

            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
