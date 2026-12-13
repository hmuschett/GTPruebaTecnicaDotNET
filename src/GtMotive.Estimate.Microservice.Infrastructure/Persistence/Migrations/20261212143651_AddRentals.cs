using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GtMotive.Estimate.Microservice.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRentals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "Rentals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    VehicleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PersonId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RentedAtUtc = table.Column<long>(type: "INTEGER", nullable: false),
                    ReturnedAtUtc = table.Column<long>(type: "INTEGER", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rentals", rental => rental.Id);
                    table.CheckConstraint("CK_Rentals_ReturnTime", "ReturnedAtUtc IS NULL OR ReturnedAtUtc >= RentedAtUtc");
                    table.ForeignKey(
                        name: "FK_Rentals_Vehicles_VehicleId",
                        column: rental => rental.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_PersonId",
                table: "Rentals",
                column: "PersonId",
                unique: true,
                filter: "ReturnedAtUtc IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_VehicleId",
                table: "Rentals",
                column: "VehicleId",
                unique: true,
                filter: "ReturnedAtUtc IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ArgumentNullException.ThrowIfNull(migrationBuilder);
            migrationBuilder.DropTable(
                name: "Rentals");
        }
    }
}
