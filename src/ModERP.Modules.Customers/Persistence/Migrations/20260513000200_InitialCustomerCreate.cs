using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ModERP.Modules.Customers.Persistence;

#nullable disable

namespace ModERP.Modules.Customers.Persistence.Migrations;

[DbContext(typeof(CustomerDbContext))]
[Migration("20260513000200_InitialCustomerCreate")]
public partial class InitialCustomerCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "customers_Customers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Code = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                TaxNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                Email = table.Column<string>(type: "TEXT", maxLength: 320, nullable: true),
                Address = table.Column<string>(type: "TEXT", maxLength: 512, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_customers_Customers", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_customers_Customers_Code",
            table: "customers_Customers",
            column: "Code",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "customers_Customers");
    }
}
