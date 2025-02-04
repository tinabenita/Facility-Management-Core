using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FEM.Core.FacilityManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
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
                    LowercaseName = table.Column<string>(type: "text", nullable: false),
                    StreetAddress = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    PinCode = table.Column<string>(type: "text", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetA = table.Column<decimal>(type: "numeric", nullable: false),
                    TargetB = table.Column<decimal>(type: "numeric", nullable: false),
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
                columns: new[] { "FacilityId", "City", "Country", "CreatedUser", "IsActive", "LowercaseName", "Name", "OrganizationId", "PinCode", "StreetAddress", "TargetA", "TargetB", "UpdatedAt", "UpdatedUser" },
                values: new object[,]
                {
                    { new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa6"), "Mangaluru", "India", new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740"), true, "citadel mindspace", "Citadel Mindspace", new Guid("04ca782c-ad9d-4d37-a9a3-1b2e0ea7bedb"), "575002", "Yeyyadi", 1000.05m, 10000.18m, new DateTime(2025, 2, 4, 9, 19, 0, 248, DateTimeKind.Utc).AddTicks(6488), new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740") },
                    { new Guid("6cac4006-1b4f-40b6-a5c1-058be939d499"), "Mangaluru", "India", new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740"), true, "ajanta", "Ajanta", new Guid("3fd97970-0b96-4cbd-bd71-a61adbeefc03"), "575002", "Bejai kapikad", 2000.05m, 30000.18m, new DateTime(2025, 2, 4, 9, 19, 0, 248, DateTimeKind.Utc).AddTicks(6518), new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740") },
                    { new Guid("915839a2-81c2-4e9d-9bc5-3adefd8bc042"), "Mangaluru", "India", new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740"), true, "vertex", "Vertex", new Guid("3fd97970-0b96-4cbd-bd71-a61adbeefc03"), "575002", "Bejai kapikad", 2000.05m, 30000.18m, new DateTime(2025, 2, 4, 9, 19, 0, 248, DateTimeKind.Utc).AddTicks(6509), new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740") },
                    { new Guid("d559d7b2-d604-4d0f-980f-994961afa4a3"), "Mangaluru", "India", new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740"), true, "ashoka", "Ashoka", new Guid("1e3ae92b-1838-4e10-936c-00d387dc28bc"), "575002", "Bejai kapikad", 30000.05m, 40000.18m, new DateTime(2025, 2, 4, 9, 19, 0, 248, DateTimeKind.Utc).AddTicks(6524), new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740") },
                    { new Guid("e20b26fb-7f15-4386-9c3c-649d6474e506"), "Mangaluru", "India", new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740"), true, "citrus", "Citrus", new Guid("1e3ae92b-1838-4e10-936c-00d387dc28bc"), "575002", "Yeyyadi", 36700.05m, 45700.18m, new DateTime(2025, 2, 4, 9, 19, 0, 248, DateTimeKind.Utc).AddTicks(6531), new Guid("4d70dbab-6e7b-4b95-948c-a35f6eefd740") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Facilities");
        }
    }
}
