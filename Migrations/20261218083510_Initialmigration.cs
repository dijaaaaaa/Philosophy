using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Philospoher_Database.Migrations
{
    /// <inheritdoc />
    public partial class Initialmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhilospohySchools",
                columns: table => new
                {
                    PhilosophySchoolID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Founded = table.Column<DateOnly>(type: "date", nullable: true),
                    LocatedIn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Philospo__249AE7B7BEE9F0D8", x => x.PhilosophySchoolID);
                });

            migrationBuilder.CreateTable(
                name: "Philosophers",
                columns: table => new
                {
                    PhilosopherID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhilosphySchoolID = table.Column<int>(type: "int", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PlaceOfBirth = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    DateOfDeath = table.Column<DateOnly>(type: "date", nullable: true),
                    CaouseOfDeath = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PlaceOfDeath = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LifeSpan = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Philosop__9CBDC0CD524713C8", x => x.PhilosopherID);
                    table.ForeignKey(
                        name: "FK__Philosoph__Philo__3B75D760",
                        column: x => x.PhilosphySchoolID,
                        principalTable: "PhilospohySchools",
                        principalColumn: "PhilosophySchoolID");
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BookID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhilosopherID = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PublicationYear = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Books__3DE0C2271CD86C51", x => x.BookID);
                    table.ForeignKey(
                        name: "FK__Books__Philosoph__3E52440B",
                        column: x => x.PhilosopherID,
                        principalTable: "Philosophers",
                        principalColumn: "PhilosopherID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_PhilosopherID",
                table: "Books",
                column: "PhilosopherID");

            migrationBuilder.CreateIndex(
                name: "IX_Philosophers_PhilosphySchoolID",
                table: "Philosophers",
                column: "PhilosphySchoolID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Philosophers");

            migrationBuilder.DropTable(
                name: "PhilospohySchools");
        }
    }
}
