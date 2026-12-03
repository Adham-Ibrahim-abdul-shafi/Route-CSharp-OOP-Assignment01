using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace OOP___Smart_Delivery_Management_System
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }



        public string TrackingCode
        {
            get { return trackingCode; }
           private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;


            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;

            }
        }

        public decimal Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                    weight = value;

            }

        }

        public decimal DeliveryFee
        {
            get => deliveryFee;
           private set
            {
                if(value > 0)
                    deliveryFee = value;
            }
        }

        public decimal EstimatedCost => DeliveryFee + (Weight * 5);

        Shipment(string trackingCode) : 
            this(trackingCode, "Unknown", 1,50,default)
        {

        }


      public  Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) 
        {
            this.trackingCode = "UnKnown";
            this.description = "UnKnown";
            this.weight = 1;
            this.deliveryFee = 50;
            Destination = default;
            

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


        public void UpdateDeliveryFee(decimal deliveryFee) => DeliveryFee = deliveryFee;

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");

            
        }

        

        public override bool Equals(object? obj)
        {
            if (obj is not Shipment) return false;
            if(obj is null) return false;
            Shipment other = (Shipment)obj;

            return other.trackingCode == trackingCode ;
        }
    }
}
