using FEM.Core.FacilityManagement.Domain.Models;
using FluentAssertions;

namespace FEM.Core.FacilityManagement.Domain.Test
{
    public class DomainTest
    {
        [Theory]
        [InlineData("d9b7a7e4-9c3e-4cfc-8d6c-00123a4b5c6d")] 
        [InlineData("12345678-1234-1234-1234-123456789abc")] 
        public void FacilityId_ShouldBeSet_WhenValidGuidProvided(string guidValue)
        {
            Facility facility = new();

            facility.FacilityId = Guid.Parse(guidValue);

            facility.FacilityId.Should().Be(Guid.Parse(guidValue));
        }

        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000000")]
        public void Id_ShouldNotThrow_ArgumentException_When_DefaultValue(Guid facilityId)
        {
            Facility facility = new();

            Action act = () => facility.FacilityId = facilityId;

            act.Should().NotThrow();
        }


        [Theory]
        [InlineData("ValidName")]
        [InlineData("Short")]
        [InlineData("ThisNameHasExactlyThirtyCharac")]
        public void Name_ShouldNotThrow_When_ValidValue(string validName)
        {
            Facility facility = new();

            Action act = () => facility.Name = validName;

            act.Should().NotThrow();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Name_ShouldThrow_Exception_When_NameIsNullOrEmpty(string invalidName)
        {
            Facility facility = new();

            Action act = () => facility.Name = invalidName;

            act.Should().Throw<Exception>()
               .WithMessage("Facility name is empty");
        }

        [Theory]
        [InlineData("AB")]
        [InlineData("ThisNameIsWayTooLongAndExceedsThirtyCharacters")]
        public void Name_ShouldThrow_Exception_When_NameLengthIsInvalid(string invalidName)
        {
            Facility facility = new();

            Action act = () => facility.Name = invalidName;

            act.Should().Throw<Exception>()
               .WithMessage("Facility name has insufficient characters");
        }


        [Theory]
        [InlineData("123 Main St")]
        [InlineData("456 Elm Avenue")]
        [InlineData("789 Oak Boulevard, Apt 5B")]
        public void StreetAddress_ShouldNotThrow_When_ValidValue(string validAddress)
        {
            Facility facility = new();

            Action act = () => facility.StreetAddress = validAddress;

            act.Should().NotThrow();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void StreetAddress_ShouldThrow_Exception_When_EmptyOrNull(string invalidAddress)
        {
            Facility facility = new();

            Action act = () => facility.StreetAddress = invalidAddress;

            act.Should().Throw<Exception>()
               .WithMessage("Street Address is empty");
        }

        [Theory]
        [InlineData("123")]
        [InlineData("A")]
        [InlineData("This address is way too long for the allowed character limit of forty")]
        public void StreetAddress_ShouldThrow_Exception_When_LengthIsInvalid(string invalidAddress)
        {
            Facility facility = new();

            Action act = () => facility.StreetAddress = invalidAddress;

            act.Should().Throw<Exception>()
               .WithMessage("Street Address has insufficient characters");
        }

        [Theory]
        [InlineData("New York")]
        [InlineData("Los Angeles")]
        [InlineData("Tokyo")]
        public void City_ShouldNotThrow_When_ValidValue(string validCity)
        {
            Facility facility = new();

            Action act = () => facility.City = validCity;

            act.Should().NotThrow();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void City_ShouldThrow_ArgumentException_When_ValueIsNullOrWhitespace(string invalidCity)
        {
            Facility facility = new();

            Action act = () => facility.City = invalidCity;

            act.Should().Throw<ArgumentException>()
               .WithMessage("City field is required.");
        }

        [Theory]
        [InlineData("12345")]
        [InlineData("67890")]
        [InlineData("90210")]
        public void PinCode_ShouldNotThrow_When_ValidValue(string validPinCode)
        {
            Facility facility = new();

            Action act = () => facility.PinCode = validPinCode;

            act.Should().NotThrow();
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void PinCode_ShouldThrow_ArgumentException_When_ValueIsNullOrWhitespace(string invalidPinCode)
        {
            Facility facility = new();

            Action act = () => facility.PinCode = invalidPinCode;

            act.Should().Throw<ArgumentException>()
               .WithMessage("Pincode field is required.");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(100.5)]
        [InlineData(9999.99)]
        public void TargetA_ShouldNotThrow_When_NonZeroValue(decimal validTargetA)
        {
            Facility facility = new();

            Action act = () => facility.TargetA = validTargetA;

            act.Should().NotThrow();
        }

        [Fact]
        public void TargetA_ShouldThrow_ArgumentNullException_When_ValueIsZero()
        {
            Facility facility = new();

            Action act = () => facility.TargetA = 0;

            act.Should().Throw<ArgumentNullException>()
               .WithMessage("Value cannot be null. (Parameter 'Target A cannot be Zero')");
        }
    }
}