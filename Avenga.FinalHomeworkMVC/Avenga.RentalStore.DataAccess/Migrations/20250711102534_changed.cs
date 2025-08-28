using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Avenga.RentalStore.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class changed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ManagerPassword",
                table: "Managers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1,
                column: "ManagerPassword",
                value: "1234");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ManagerPassword",
                value: "2345");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3,
                column: "ManagerPassword",
                value: "3456");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 4,
                column: "ManagerPassword",
                value: "4567");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 5,
                column: "ManagerPassword",
                value: "5678");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 6,
                column: "ManagerPassword",
                value: "6789");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 7,
                column: "ManagerPassword",
                value: "7890");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 8,
                column: "ManagerPassword",
                value: "8901");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 9,
                column: "ManagerPassword",
                value: "9012");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 10,
                column: "ManagerPassword",
                value: "1012");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ManagerPassword",
                table: "Managers",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1,
                column: "ManagerPassword",
                value: 1234);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2,
                column: "ManagerPassword",
                value: 2345);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3,
                column: "ManagerPassword",
                value: 3456);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 4,
                column: "ManagerPassword",
                value: 4567);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 5,
                column: "ManagerPassword",
                value: 5678);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 6,
                column: "ManagerPassword",
                value: 6789);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 7,
                column: "ManagerPassword",
                value: 7890);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 8,
                column: "ManagerPassword",
                value: 8901);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 9,
                column: "ManagerPassword",
                value: 9012);

            migrationBuilder.UpdateData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 10,
                column: "ManagerPassword",
                value: 1012);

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
    }
}
