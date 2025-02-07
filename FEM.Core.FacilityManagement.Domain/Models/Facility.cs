using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FEM.Core.FacilityManagement.Domain.Models;

public class Facility
{
    private Guid facilityId;

    public Guid FacilityId
    {
        get 
        { 
            return facilityId; 
        }
        set
        {
            if (value == Guid.Empty)
            {
                facilityId = Guid.NewGuid();
            }
            facilityId = value;
        }
    }

    private string name = string.Empty;

    public string Name
    {
        get 
        { 
            return name; 
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("Facility name is empty");
            }

            string pattern = @"^[a-zA-Z0-9\s\*\(\)][a-zA-Z0-9\s&\-\.',!@#$%\(\)\*]{0,48}[a-zA-Z0-9\*!.]$";
            if (!Regex.IsMatch(value, pattern))
                throw new ArgumentException("Invaild facility name");

            name = value;
        }
    }


    private string streetAddress = string.Empty;

    public string StreetAddress
    {
        get 
        { 
            return streetAddress; 
        }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception("Street Address is empty");
            }
            if (value.Length > 40 || value.Length < 6)
            {
                throw new Exception("Street Address has insufficient characters");
            }
            streetAddress = value;
        }
    }

    private string city =  string.Empty;

    public string City
    {
        get 
        { 
            return city; 
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("City field is required.");
            }
            city = value;
        }
    }

    private string country = string.Empty;

    public string Country
    {
        get 
        { 
            return country; 
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Country field is required.");
            }
            country = value;
        }
    }

    private string pincode = string.Empty;

    public string PinCode
    {
        get 
        { 
            return pincode; 
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Pincode field is required.");
            }

            string pattern = @"^(?=.*\d)(?!.*[ _-]{2})[a-zA-Z0-9_ -]{3,11}[a-zA-Z0-9]$";

            if (!Regex.IsMatch(value, pattern))
                throw new ArgumentOutOfRangeException("Please enter a valid Postal code");

            pincode = value;
        }
    }

    private Guid organizationId;

    public Guid OrganizationId
    {
        get 
        { 
            return organizationId; 
        }
        set
        {
            if (value == Guid.Empty)
            {
                organizationId = Guid.NewGuid();
            }
            organizationId = value;
        }
    }

    private decimal targetA;

    public decimal TargetA
    {
        get 
        { 
            return targetA; 
        }
        set 
        {
            if (value == 0)
                throw new ArgumentNullException("Target A cannot be Zero");

            targetA = value; 
        }
    }


    private decimal targetB;

    public decimal TargetB
    {
        get
        {
            return targetB;
        }
        set
        {
            if (value == 0)
                throw new ArgumentNullException("Target B cannot be Zero");

            targetB = value;
        }
    }


    private DateTime createdAt;

    public DateTime CreatedAt
    {
        get
        {
            return createdAt;
        }
        set
        {
            createdAt = value;
        }
    }

    private DateTime updatedAt;

    public DateTime UpdatedAt
    {
        get
        {
            return updatedAt;
        }
        set
        {
            updatedAt = value;
        }
    }

    private Guid createdUser;

    public Guid CreatedUser
    {
        get
        {
            return createdUser;
        }
        set
        {
            if (value == Guid.Empty)
                throw new ArgumentNullException("Created User cannot be empty.");
            createdUser = value;
        }
    }

    private Guid updatedUser;

    public Guid UpdatedUser
    {
        get
        {
            return updatedUser;
        }
        set
        {
            if (value == Guid.Empty)
                throw new ArgumentNullException("Updated User cannot be empty.");
            updatedUser = value;
        }
    }

    private bool isActive;

    public bool IsActive
    {
        get
        {
            return isActive;
        }
        set
        {
            isActive = value;
        }
    }

}
