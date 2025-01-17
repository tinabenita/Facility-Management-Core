using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FEM.Core.FacilityManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitailMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Facilities",
                columns: table => new
                {
                    FacilityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    StreetAddress = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    PinCode = table.Column<string>(type: "text", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedUser = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdatedUser = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facilities", x => x.FacilityId);
                });

            migrationBuilder.InsertData(
                table: "Facilities",
                columns: new[] { "FacilityId", "City", "Country", "CreatedUser", "IsActive", "Name", "OrganizationId", "PinCode", "StreetAddress", "UpdatedAt", "UpdatedUser" },
                values: new object[] { new Guid("2972805b-9112-4361-8db9-c5855927d5fe"), "Mangalore", "India", new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740"), true, "Citadel Mindspace", new Guid("04ca782c-ad9d-4d37-a9a3-1b2e0ea7bedb"), "575002", "Yeyyadi", new DateTime(2025, 1, 17, 12, 41, 6, 190, DateTimeKind.Utc).AddTicks(5797), new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Facilities");
        }
    }
}
