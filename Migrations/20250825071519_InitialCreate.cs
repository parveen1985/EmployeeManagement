using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<int>(type: "int", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Employee",
                columns: new[] { "Id", "Department", "Email", "HireDate", "Name", "Salary" },
                values: new object[,]
                {
                    { 1, 0, "john@gmail.com", new DateTime(2023, 8, 25, 0, 0, 0, 0, DateTimeKind.Local), "John", 60000m },
                    { 2, 1, "madan.gmail.com", new DateTime(2024, 8, 25, 0, 0, 0, 0, DateTimeKind.Local), "Madan", 50000m },
                    { 3, 2, "mydeen@gmail.com", new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Local), "Mydeen", 70000m },
                    { 4, 3, "parveen@gmail.com", new DateTime(2025, 5, 25, 0, 0, 0, 0, DateTimeKind.Local), "Parveen", 65000m },
                    { 5, 0, "nisha@gmail.com", new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Local), "Nisha", 80000m },
                    { 6, 0, "kamal@gmail.com", new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Local), "Kamal", 80000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employee");
        }
    }
}
