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
                    FacilityId = Guid.Parse("2972805b-9112-4361-8db9-c5855927d5fe"),
                    Name = "Citadel Mindspace",
                    StreetAddress = "Yeyyadi",
                    City = "Mangalore",
                    Country = "India",
                    PinCode = "575002",
                    OrganizationId = Guid.Parse("04ca782c-ad9d-4d37-a9a3-1b2e0ea7bedb"),
                    CreatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedUser = Guid.Parse("4d70dbab-6e7b-4b95-948c-a35f6eefd740"),
                    UpdatedAt = DateTime.UtcNow,
                    TargetA = 1000.05m,
                    TargetB = 10000.18m,
                    IsActive = true
                });
        }



    }
}
