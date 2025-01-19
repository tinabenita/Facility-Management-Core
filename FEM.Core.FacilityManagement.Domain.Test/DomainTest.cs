using FEM.Core.FacilityManagement.Domain.Models;
using FluentAssertions;

namespace FEM.Core.FacilityManagement.Domain.Test
{
    public class DomainTest
    {
        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000000")] // Empty Guid
        [InlineData("d9b7a7e4-9c3e-4cfc-8d6c-00123a4b5c6d")] // Valid Guid
        public void FacilityId_ShouldGenerateNewGuid_WhenEmptyOrAcceptValidGuid(string guidValue)
        {
            // Arrange
            Facility facility = new();

            // Act
            facility.FacilityId = Guid.Parse(guidValue);

            // Assert
            if (guidValue == Guid.Empty.ToString())
            {
                facility.FacilityId.Should().NotBe(Guid.Empty);
                facility.FacilityId.Should().NotBe(Guid.Parse(guidValue)); // Ensures a new Guid is generated
            }
            else
            {
                facility.FacilityId.Should().Be(Guid.Parse(guidValue)); // Ensures the provided valid Guid is assigned
            }
        }
    }
}