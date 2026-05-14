using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ModERP.Modules.Trucks.Persistence;

#nullable disable

namespace ModERP.Modules.Trucks.Persistence.Migrations;

[DbContext(typeof(TruckDbContext))]
[Migration("20260513000100_InitialTruckCreate")]
public partial class InitialTruckCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "trucks_Trucks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Code = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_trucks_Trucks", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_trucks_Trucks_Code",
            table: "trucks_Trucks",
            column: "Code",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "trucks_Trucks");
    }
}
