using System.ComponentModel.DataAnnotations;
using FEM.Core.FacilityManagement.Application.DTO;
using FluentAssertions;

namespace FEM.Core.FacilityManagement.Application.Test
{
    public class RequestFacilityDtoTest
    {
        private readonly RequestFacilityDTO request = new()
        {
            Name = "Citadel Mindspace",
            StreetAddress = "Yeyyadi",
            City = "Managalore",
            Country = "India",
            PinCode = "575002",
            TargetA = 1000.0m,
            TargetB = 20000.0m
        };

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Name_ShouldBeInvalid_WhenNullOrEmpty(string name)
        {
            request.Name = name;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            if (string.IsNullOrEmpty(name))
            {
                validationResults.Should().Contain(r => r.ErrorMessage == "The Name field is required.");
            }

            isValid.Should().BeFalse();
        }

        [Theory]
        [InlineData("Ajanta Business")]
        [InlineData("Vertex")]
        public void Name_IsValid(string name)
        {
            request.Name = name;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);


            validationResults.Should().BeEmpty();
            isValid.Should().BeTrue();
        }

        [Theory]
        [InlineData("ThisNameIsWayTooLongForTheValidationRules", "The field Name must be a string or array type with a maximum length of '30'.")] 
        public void Name_ShouldBeInvalid_WhenLengthIsOutOfRange(string name, string errorMessage)
        {
            request.Name = name;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().Contain(r => r.ErrorMessage == errorMessage);
            isValid.Should().BeFalse();
        }


        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void StreetAddress_ShouldBeInvalid_WhenNullOrEmpty(string streetAddress)
        {
            request.StreetAddress = streetAddress;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            if (string.IsNullOrEmpty(streetAddress))
            {
                validationResults.Should().Contain(r => r.ErrorMessage == "The StreetAddress field is required.");
            }

            isValid.Should().BeFalse();
        }

        [Theory]
        [InlineData("Bejai Kapikad")]
        [InlineData("Balalbagh")]
        public void StreetAddress_IsValid(string streetAddress)
        {
            request.StreetAddress = streetAddress;
            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);


            validationResults.Should().BeEmpty();
            isValid.Should().BeTrue();
        }

        [Theory]
        [InlineData("A", "The field StreetAddress must be a string or array type with a minimum length of '3'.")] // Too short
        [InlineData("ThisStreetAddressIsWayTooLongForValidationRules", "The field StreetAddress must be a string or array type with a maximum length of '30'.")] // Too long
        public void StreetAddress_ShouldBeInvalid_WhenLengthIsOutOfRange(string streetAddress, string errorMessage)
        {
            request.StreetAddress = streetAddress;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().Contain(r => r.ErrorMessage == errorMessage);
            isValid.Should().BeFalse();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void PinCode_ShouldBeInvalid_WhenNullOrEmpty(string pinCode)
        {
            request.PinCode = pinCode;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            if (string.IsNullOrEmpty(pinCode))
            {
                validationResults.Should().Contain(r => r.ErrorMessage == "The PinCode field is required.");
            }

            isValid.Should().BeFalse();
        }

        [Theory]
        [InlineData("575003")]
        [InlineData("W1A023")]
        public void PinCode_IsValid (string pinCode)
        {
            request.PinCode = pinCode;
            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);


            validationResults.Should().BeEmpty();
            isValid.Should().BeTrue();
        }

        [Theory]
        [InlineData("AB")] // Too short
        [InlineData("ABC1234")] // Too long
        [InlineData("123@#")] // Invalid characters
        public void PinCode_ShouldBeInvalid_WhenRegexFails(string pinCode)
        {
            request.PinCode = pinCode;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().Contain(r => r.ErrorMessage == "Please enter a valid Postal Code");
            isValid.Should().BeFalse();
        }

        [Theory]
        [InlineData("A", "The field City must be a string or array type with a minimum length of '3'.")] // Too short
        [InlineData("ThisCityNameIsWayTooLongForValidationRules", "The field City must be a string or array type with a maximum length of '30'.")] // Too long
        public void City_ShouldBeInvalid_WhenLengthIsOutOfRange(string city, string expectedErrorMessage)
        {
            request.City = city;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().Contain(r => r.ErrorMessage == expectedErrorMessage);
            isValid.Should().BeFalse();
        }



        [Theory]
        [InlineData("New York")]
        [InlineData("AValidCityNameWithin30Chars")]
        public void City_ShouldBeValid_WhenProperlySet(string city)
        {
            request.City = city;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().BeEmpty();
            isValid.Should().BeTrue();
        }


        [Theory]
        [InlineData(null, "The Country field is required.")]
        [InlineData("", "The Country field is required.")]
        [InlineData("A", "The field Country must be a string or array type with a minimum length of '2'.")] // Too short
        [InlineData("ThisCountryNameIsWayTooLongForValidationRules", "The field Country must be a string or array type with a maximum length of '30'.")] // Too long
        public void Country_ShouldBeInvalid_WhenNullOrEmptyOrLengthIsOutOfRange(string country, string expectedErrorMessage)
        {
            request.Country = country;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            if (string.IsNullOrEmpty(country))
            {
                validationResults.Should().Contain(r => r.ErrorMessage == expectedErrorMessage);
            }
            else
            {
                validationResults.Should().Contain(r => r.ErrorMessage == expectedErrorMessage);
            }

            isValid.Should().BeFalse();
        }


        [Theory]
        [InlineData("US")]
        [InlineData("India")]
        [InlineData("AValidCountryNameWithin30Chars")]
        public void Country_ShouldBeValid_WhenProperlySet(string country)
        {
            request.Country = country;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().BeEmpty();
            isValid.Should().BeTrue();
        }


        [Theory]
        [InlineData(1.0)]
        [InlineData(100.5)]
        [InlineData(1000000.99)]
        public void TargetA_ShouldBeValid_WhenProperlySet(decimal targetA)
        {
            request.TargetA = targetA;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().BeEmpty();
            isValid.Should().BeTrue();
        }


        [Theory]
        [InlineData(1.0)]
        [InlineData(200.75)]
        [InlineData(999999.99)]
        public void TargetB_ShouldBeValid_WhenProperlySet(decimal targetB)
        {
            request.TargetB = targetB;

            var validationResults = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(request, new ValidationContext(request), validationResults, true);

            validationResults.Should().BeEmpty();
            isValid.Should().BeTrue();
        }

    }
}