using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5.Classes
{
    internal class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(int buidingNumber, string street, string city)
        {
            BuildingNumber = buidingNumber;
            Street = street;
            City = city;
        }

        public string GetFullAddress()
        {
            return ($"{BuildingNumber} {Street}, {City}");
        }
    }
}
