using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Avenga.RentalStore.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addedImg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImagePath",
                value: "/images/movies/action.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImagePath",
                value: "/images/movies/drama.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagePath",
                value: "/images/movies/sci-fi.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImagePath",
                value: "/images/movies/sci-fi.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImagePath",
                value: "/images/movies/horrorr.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagePath",
                value: "/images/movies/comedy.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImagePath",
                value: "/images/movies/drama.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagePath",
                value: "/images/movies/horrorr.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImagePath",
                value: "/images/movies/action.jpg");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImagePath",
                value: "/images/movies/drama.jpg");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Movies");

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 1, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9620), new DateTime(2025, 7, 6, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9626) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 3, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9628), new DateTime(2025, 7, 9, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9629) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 4, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9631), new DateTime(2025, 7, 10, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9633) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 6, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9635), new DateTime(2025, 7, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9636) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 29, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9638), new DateTime(2025, 7, 4, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9639) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 8, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9641), new DateTime(2025, 7, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9643) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 7, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9644), new DateTime(2025, 7, 10, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9646) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 9, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9648), new DateTime(2025, 7, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9649) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 5, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9651), new DateTime(2025, 7, 9, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9652) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 10, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9654), new DateTime(2025, 7, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9655) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 1, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9383));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2024, 11, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9444));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2024, 7, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9447));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 4, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9450));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2023, 7, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9453));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2024, 9, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9455));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 2, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9457));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 6, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9460));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2024, 12, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9462));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 3, 11, 12, 25, 34, 55, DateTimeKind.Local).AddTicks(9464));
        }
    }
}
