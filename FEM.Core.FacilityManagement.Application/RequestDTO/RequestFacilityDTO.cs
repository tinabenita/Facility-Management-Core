using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEM.Core.FacilityManagement.Application.DTO
{
    internal class RequestFacilityDTO
    {


        private string name = string.Empty;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Facility name is empty");
                }
                if (value.Length > 30 || value.Length < 3)
                {
                    throw new Exception("Facility name has insufficent characters");
                }
                name = value;
            }
        }

        private string streetAddress = string.Empty;

        public string StreetAddress
        {
            get { return streetAddress; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Street Address is empty");
                }
                if (value.Length > 40 || value.Length < 6)
                {
                    throw new Exception("Street Address has insufficent characters");
                }
                name = value;
            }
        }

        private Guid city;

        public Guid City
        {
            get { return city; }
            set
            {
                if (value.Equals(Guid.Empty))
                {
                    throw new ArgumentException("City field is required(0)");
                }
                city = value;
            }
        }

        private Guid country;

        public Guid Country
        {
            get { return country; }
            set
            {
                if (value.Equals(Guid.Empty))
                {
                    throw new ArgumentException("Country field is required(0)");
                }
                country = value;
            }
        }

        private Guid pincode;

        public Guid Pincode
        {
            get { return pincode; }
            set
            {
                if (value.Equals(Guid.Empty))
                {
                    throw new ArgumentException("Pincode is required(0)");
                }
                pincode = value;
            }
        }

        private Guid organizationId;

        public Guid OrganizationId
        {
            get { return organizationId; }
            set
            {
                if (value == Guid.Empty)
                {
                    organizationId = Guid.NewGuid();
                }
                organizationId = value;
            }
        }
    }
}
