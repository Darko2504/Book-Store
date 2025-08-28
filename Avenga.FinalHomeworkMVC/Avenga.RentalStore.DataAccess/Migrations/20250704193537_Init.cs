using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Avenga.RentalStore.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Casts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Part = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Casts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<int>(type: "int", nullable: false),
                    Language = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Length = table.Column<TimeSpan>(type: "time", nullable: false),
                    AgeRestriction = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rentals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RentedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rentals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSubscriptionExpired = table.Column<bool>(type: "bit", nullable: false),
                    SubscriptionType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Casts",
                columns: new[] { "Id", "MovieId", "Name", "Part" },
                values: new object[,]
                {
                    { 1, 1, "Daniel Craig", 1 },
                    { 2, 2, "Sam Mendes", 3 },
                    { 3, 2, "Song Kang-ho", 1 },
                    { 4, 3, "Bong Joon-ho", 4 },
                    { 5, 4, "Robert Downey Jr.", 1 },
                    { 6, 7, "Joss Whedon", 2 },
                    { 7, 8, "Matthew McConaughey", 5 },
                    { 8, 9, "Christopher Nolan", 6 },
                    { 9, 3, "Jack Nicholson", 1 },
                    { 10, 6, "Stanley Kubrick", 2 }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "AgeRestriction", "Genre", "IsAvailable", "Language", "Length", "Quantity", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { 1, 13, 1, true, 1, new TimeSpan(0, 2, 23, 0, 0), 5, new DateTime(2012, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Skyfall" },
                    { 2, 18, 3, true, 4, new TimeSpan(0, 2, 12, 0, 0), 3, new DateTime(2019, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Parasite" },
                    { 3, 13, 5, false, 1, new TimeSpan(0, 2, 23, 0, 0), 0, new DateTime(2012, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Avengers" },
                    { 4, 10, 5, true, 1, new TimeSpan(0, 2, 49, 0, 0), 4, new DateTime(2014, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Interstellar" },
                    { 5, 18, 4, true, 1, new TimeSpan(0, 2, 26, 0, 0), 2, new DateTime(1980, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Shining" },
                    { 6, 12, 2, true, 3, new TimeSpan(0, 2, 2, 0, 0), 3, new DateTime(2001, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amélie" },
                    { 7, 13, 3, false, 4, new TimeSpan(0, 1, 56, 0, 0), 0, new DateTime(1997, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Life Is Beautiful" },
                    { 8, 17, 4, true, 1, new TimeSpan(0, 1, 44, 0, 0), 6, new DateTime(2017, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Get Out" },
                    { 9, 13, 1, true, 1, new TimeSpan(0, 2, 28, 0, 0), 7, new DateTime(2010, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Inception" },
                    { 10, 15, 3, true, 2, new TimeSpan(0, 1, 58, 0, 0), 2, new DateTime(2006, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pan's Labyrinth" }
                });

            migrationBuilder.InsertData(
                table: "Rentals",
                columns: new[] { "Id", "MovieId", "RentedOn", "ReturnedOn", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 6, 24, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6291), new DateTime(2025, 6, 29, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6297), 1 },
                    { 2, 2, new DateTime(2025, 6, 26, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6302), new DateTime(2025, 7, 2, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6304), 2 },
                    { 3, 3, new DateTime(2025, 6, 27, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6308), new DateTime(2025, 7, 3, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6310), 3 },
                    { 4, 4, new DateTime(2025, 6, 29, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6314), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6316), 4 },
                    { 5, 5, new DateTime(2025, 6, 22, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6319), new DateTime(2025, 6, 27, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6322), 5 },
                    { 6, 6, new DateTime(2025, 7, 1, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6325), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6328), 6 },
                    { 7, 7, new DateTime(2025, 6, 30, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6331), new DateTime(2025, 7, 3, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6333), 7 },
                    { 8, 8, new DateTime(2025, 7, 2, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6337), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6339), 8 },
                    { 9, 9, new DateTime(2025, 6, 28, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6342), new DateTime(2025, 7, 2, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6344), 9 },
                    { 10, 10, new DateTime(2025, 7, 3, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6348), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6350), 10 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Age", "CardNumber", "CreatedOn", "FullName", "IsSubscriptionExpired", "SubscriptionType" },
                values: new object[,]
                {
                    { 1, 25, "1234-5678", new DateTime(2025, 1, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5812), "Alice Smith", false, 1 },
                    { 2, 30, "2345-6789", new DateTime(2024, 11, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5882), "Bob Johnson", true, 2 },
                    { 3, 22, "3456-7890", new DateTime(2024, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5888), "Charlie Brown", false, 1 },
                    { 4, 28, "4567-8901", new DateTime(2025, 4, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5895), "Diana Prince", false, 2 },
                    { 5, 35, "5678-9012", new DateTime(2023, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5900), "Eve Torres", true, 1 },
                    { 6, 40, "6789-0123", new DateTime(2024, 9, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5904), "Frank Castle", false, 2 },
                    { 7, 29, "7890-1234", new DateTime(2025, 2, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5908), "Grace Hopper", false, 1 },
                    { 8, 33, "8901-2345", new DateTime(2025, 6, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5912), "Hank Pym", true, 2 },
                    { 9, 21, "9012-3456", new DateTime(2024, 12, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5916), "Ivy League", false, 1 },
                    { 10, 27, "0123-4567", new DateTime(2025, 3, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5920), "Jake Long", true, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Casts");

            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "Rentals");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
