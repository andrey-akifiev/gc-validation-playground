using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GcValidationPlayground.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    AccNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PolicyTermNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    ExposureTypeCovered = table.Column<int>(type: "int", nullable: false),
                    Lob = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PolInceptDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PolExpireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LayerAttachment = table.Column<long>(type: "bigint", nullable: false),
                    LayerLimit = table.Column<long>(type: "bigint", nullable: false),
                    PolDed = table.Column<long>(type: "bigint", nullable: false),
                    CedantName = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    PolNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Perils = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.AccNumber);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    AccNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    LocNumber = table.Column<int>(type: "int", nullable: false),
                    StreetAddress = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    City = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Area = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    NumberOfEmployees = table.Column<int>(type: "int", nullable: true),
                    AnnualPayroll = table.Column<double>(type: "float", nullable: true),
                    MaxNumOfEmployees = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => new { x.AccNumber, x.LocNumber });
                    table.ForeignKey(
                        name: "FK_Locations_Accounts_AccNumber",
                        column: x => x.AccNumber,
                        principalTable: "Accounts",
                        principalColumn: "AccNumber",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Accounts");
        }
    }
}
