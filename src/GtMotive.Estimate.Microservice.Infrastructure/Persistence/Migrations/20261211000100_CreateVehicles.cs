using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence.Migrations
{
    public partial class CreateVehicles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LicensePlate = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Brand = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Model = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    ManufactureDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                },
                constraints: table => table.PrimaryKey("PK_Vehicles", vehicle => vehicle.Id));

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_LicensePlate",
                table: "Vehicles",
                column: "LicensePlate",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropTable(name: "Vehicles");
        }
    }
}
