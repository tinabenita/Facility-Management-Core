using FEM.Core.FacilityManagement.Domain.Models;
using FluentAssertions;

namespace FEM.Core.FacilityManagement.Domain.Test
{
    public class DomainTest
    {
        [Theory]
        [InlineData("d9b7a7e4-9c3e-4cfc-8d6c-00123a4b5c6d")] // Valid Guid
        [InlineData("12345678-1234-1234-1234-123456789abc")] // Another valid Guid
        public void FacilityId_ShouldBeSet_WhenValidGuidProvided(string guidValue)
        {
            // Arrange
            Facility facility = new();

            // Act
            facility.FacilityId = Guid.Parse(guidValue);

            // Assert
            facility.FacilityId.Should().Be(Guid.Parse(guidValue)); // The valid Guid should be assigned
        }

        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000000")] // Empty Guid
        public void FacilityId_ShouldGenerateNewGuid_WhenEmptyGuidProvided(string guidValue)
        {
            
            Facility facility = new();

            facility.FacilityId = Guid.Parse(guidValue);

            facility.FacilityId.Should().NotBe(Guid.Empty);
            
            facility.FacilityId.Should().NotBe(Guid.Parse(guidValue)); 
        }
    }
}