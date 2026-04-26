using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAppDiplomchick.Migrations
{
    /// <inheritdoc />
    public partial class AddDepartmentsSuppliers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "Supplier",
                table: "Equipments");

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_DepartmentId",
                table: "Equipments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_SupplierId",
                table: "Equipments",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Departments_DepartmentId",
                table: "Equipments",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Suppliers_SupplierId",
                table: "Equipments",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Departments_DepartmentId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Suppliers_SupplierId",
                table: "Equipments");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_DepartmentId",
                table: "Equipments");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_SupplierId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "Equipments");

            migrationBuilder.AddColumn<string>(
                name: "Department",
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
    }
}
