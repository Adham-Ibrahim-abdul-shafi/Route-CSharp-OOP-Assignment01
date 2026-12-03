using System;
using System.Collections.Generic;
using System.Text;

namespace OOP___Smart_Delivery_Management_System
{
    internal struct DeliveryAddress
    {
        public string City { get; set; }

        public string Street { get; set; }

        public int BuildingNumber { get; set; }

        public DeliveryAddress()
        {
            City = "Unknown city";
            Street = "UnKnown Street";
            BuildingNumber = 0;
        }

        public DeliveryAddress(string city,string street, int bulidingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = bulidingNumber;
        }

        public override string ToString()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }

        public string GetFullAddress()
        {
            return ToString();
        }


    }
}
