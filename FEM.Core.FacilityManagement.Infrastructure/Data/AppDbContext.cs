using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEM.Core.FacilityManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FEM.Core.FacilityManagement.Infrastructure.Data
{
    internal class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Facility> Facilities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Facility>()
                .Property(o => o.CreatedAt)
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<Facility>()
                .HasData(new Facility
                {
                    FacilityId = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
                    Name = "Citadel Mindspace",
                    LowercaseName = "citadel mindspace",
                    StreetAddress = "Yeyyadi",
                    City = "Mangaluru",
                    Country = "India",
                    PinCode = "575002",
                    OrganizationId = Guid.Parse("04ca782c-ad9d-4d37-a9a3-1b2e0ea7bedb"),
                    CreatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedAt = DateTime.UtcNow,
                    TargetA = 1000.05m,
                    TargetB = 10000.18m,
                    IsActive = true
                },
                new Facility
                {
                    FacilityId = Guid.Parse("915839a2-81c2-4e9d-9bc5-3adefd8bc042"),
                    Name = "Vertex",
                    LowercaseName = "vertex",
                    StreetAddress = "Bejai kapikad",
                    City = "Mangaluru",
                    Country = "India",
                    PinCode = "575002",
                    OrganizationId = Guid.Parse("3fd97970-0b96-4cbd-bd71-a61adbeefc03"),
                    CreatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedAt = DateTime.UtcNow,
                    TargetA = 2000.05m,
                    TargetB = 30000.18m,
                    IsActive = true
                },
                new Facility
                {
                    FacilityId = Guid.Parse("6cac4006-1b4f-40b6-a5c1-058be939d499"),
                    Name = "Ajanta",
                    LowercaseName = "ajanta",
                    StreetAddress = "Bejai kapikad",
                    City = "Mangaluru",
                    Country = "India",
                    PinCode = "575002",
                    OrganizationId = Guid.Parse("3fd97970-0b96-4cbd-bd71-a61adbeefc03"),
                    CreatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedAt = DateTime.UtcNow,
                    TargetA = 2000.05m,
                    TargetB = 30000.18m,
                    IsActive = true
                },
                new Facility
                {
                    FacilityId = Guid.Parse("d559d7b2-d604-4d0f-980f-994961afa4a3"),
                    Name = "Ashoka",
                    LowercaseName = "ashoka",
                    StreetAddress = "Bejai kapikad",
                    City = "Mangaluru",
                    Country = "India",
                    PinCode = "575002",
                    OrganizationId = Guid.Parse("1e3ae92b-1838-4e10-936c-00d387dc28bc"),
                    CreatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedAt = DateTime.UtcNow,
                    TargetA = 30000.05m,
                    TargetB = 40000.18m,
                    IsActive = true
                },
                new Facility
                {
                    FacilityId = Guid.Parse("e20b26fb-7f15-4386-9c3c-649d6474e506"),
                    Name = "Citrus",
                    LowercaseName = "citrus",
                    StreetAddress = "Yeyyadi",
                    City = "Mangaluru",
                    Country = "India",
                    PinCode = "575002",
                    OrganizationId = Guid.Parse("1e3ae92b-1838-4e10-936c-00d387dc28bc"),
                    CreatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedAt = DateTime.UtcNow,
                    TargetA = 36700.05m,
                    TargetB = 45700.18m,
                    IsActive = true
                }
                );
        }



    }
}
