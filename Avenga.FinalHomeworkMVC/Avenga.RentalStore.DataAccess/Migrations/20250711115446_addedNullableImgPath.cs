using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Avenga.RentalStore.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedNullableImgPath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 1, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9217), new DateTime(2025, 7, 6, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9222) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 3, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9224), new DateTime(2025, 7, 9, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9225) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 4, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9227), new DateTime(2025, 7, 10, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9228) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 6, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9230), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9231) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 29, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9232), new DateTime(2025, 7, 4, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9234) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 8, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9235), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9236) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 7, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9238), new DateTime(2025, 7, 10, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9239) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 9, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9241), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9242) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 5, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9244), new DateTime(2025, 7, 9, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9245) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 10, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9247), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9248) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 1, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(8951));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2024, 11, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9003));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2024, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9007));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 4, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9012));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2023, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9014));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2024, 9, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9017));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 2, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9019));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 6, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9021));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2024, 12, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9023));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 3, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9025));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ImagePath",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 1, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9694), new DateTime(2025, 7, 6, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9700) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 3, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9702), new DateTime(2025, 7, 9, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9704) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 4, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9706), new DateTime(2025, 7, 10, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9708) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 6, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9710), new DateTime(2025, 7, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9713) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 29, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9716), new DateTime(2025, 7, 4, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9717) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 8, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9720), new DateTime(2025, 7, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9722) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 7, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9725), new DateTime(2025, 7, 10, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9726) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 9, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9729), new DateTime(2025, 7, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9730) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 5, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9733), new DateTime(2025, 7, 9, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9735) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 10, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9737), new DateTime(2025, 7, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9739) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 1, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9460));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2024, 11, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9526));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2024, 7, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 4, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9535));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2023, 7, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9537));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2024, 9, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9540));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 2, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9543));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 6, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9545));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2024, 12, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9548));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 3, 11, 13, 44, 19, 179, DateTimeKind.Local).AddTicks(9551));
        }
    }
}
