using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Avenga.RentalStore.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ManagerAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Managers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManagerPassword = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Managers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "FirstName", "LastName", "ManagerPassword" },
                values: new object[,]
                {
                    { 1, "Alice", "Johnson", 1234 },
                    { 2, "Bob", "Smith", 2345 },
                    { 3, "Carol", "Davis", 3456 },
                    { 4, "David", "Miller", 4567 },
                    { 5, "Eva", "Taylor", 5678 },
                    { 6, "Frank", "Anderson", 6789 },
                    { 7, "Grace", "Brown", 7890 },
                    { 8, "Henry", "Wilson", 8901 },
                    { 9, "Ivy", "Moore", 9012 },
                    { 10, "Jack", "Thomas", 1012 }
                });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 1, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3977), new DateTime(2025, 7, 6, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3981) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 3, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4037), new DateTime(2025, 7, 9, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4039) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 4, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4042), new DateTime(2025, 7, 10, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4043) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 6, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4045), new DateTime(2025, 7, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4047) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 29, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4049), new DateTime(2025, 7, 4, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4050) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 8, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4052), new DateTime(2025, 7, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4053) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 7, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4055), new DateTime(2025, 7, 10, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4056) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 9, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4058), new DateTime(2025, 7, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4059) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 5, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4061), new DateTime(2025, 7, 9, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4063) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 10, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4065), new DateTime(2025, 7, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(4066) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 1, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3760));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2024, 11, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3820));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2024, 7, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3823));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 4, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3827));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2023, 7, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3829));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2024, 9, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3831));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 2, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3833));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 6, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3836));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2024, 12, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3838));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 3, 11, 11, 51, 40, 661, DateTimeKind.Local).AddTicks(3840));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Managers");

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 24, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6291), new DateTime(2025, 6, 29, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6297) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 26, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6302), new DateTime(2025, 7, 2, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6304) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 27, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6308), new DateTime(2025, 7, 3, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6310) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 29, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6314), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6316) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 22, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6319), new DateTime(2025, 6, 27, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6322) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 1, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6325), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6328) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 30, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6331), new DateTime(2025, 7, 3, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6333) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 2, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6337), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6339) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 28, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6342), new DateTime(2025, 7, 2, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6344) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 3, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6348), new DateTime(2025, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(6350) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 1, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5812));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2024, 11, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5882));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2024, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5888));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 4, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5895));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2023, 7, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5900));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2024, 9, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5904));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 2, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5908));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 6, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5912));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2024, 12, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5916));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 3, 4, 21, 35, 36, 808, DateTimeKind.Local).AddTicks(5920));
        }
    }
}
