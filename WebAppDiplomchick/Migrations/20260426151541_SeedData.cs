using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAppDiplomchick.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NextMaintenanceDate",
                table: "Equipments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PurchaseDate",
                table: "Equipments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Supplier",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "Id", "Department", "Name", "NextMaintenanceDate", "PurchaseDate", "SerialNumber", "Status", "Supplier" },
                values: new object[,]
                {
                    { 1, "Radiology", "MRI Scanner", new DateTime(2026, 4, 28, 18, 15, 41, 209, DateTimeKind.Local).AddTicks(5811), new DateTime(2024, 4, 26, 18, 15, 41, 209, DateTimeKind.Local).AddTicks(5798), "MRI-1001", "Warning", "MedTech" },
                    { 2, "Radiology", "X-Ray Machine", new DateTime(2026, 4, 16, 18, 15, 41, 209, DateTimeKind.Local).AddTicks(5818), new DateTime(2025, 4, 26, 18, 15, 41, 209, DateTimeKind.Local).AddTicks(5817), "XR-2002", "Critical", "GE Healthcare" },
                    { 3, "Cardiology", "Ultrasound Device", new DateTime(2026, 5, 11, 18, 15, 41, 209, DateTimeKind.Local).AddTicks(5840), new DateTime(2025, 10, 26, 18, 15, 41, 209, DateTimeKind.Local).AddTicks(5820), "US-3003", "Active", "Siemens" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "Department",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "NextMaintenanceDate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "PurchaseDate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "Supplier",
                table: "Equipments");
        }
    }
}
