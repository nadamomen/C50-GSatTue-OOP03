using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class Shipment
    {
        string TrackingCode;
        string Description = "Unknown";
        double Weight = 1;
        decimal DeliveryFee = 50;
        public DeliveryAddress Destination { get; set; }

        public string _TrackingCode
        {
           
            get
            {
                return TrackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    TrackingCode = value;
                }

            }
        }
        public string _Description
        {
            get
            {
                return Description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    Description = value;
                }

            }
        }
        public double _Weight
        {
            get
            {
                return Weight;
            }
            set
            {
                if (value > 0)
                {
                    Weight = value;
                }

            }

        }
        public decimal _DeliveryFee
        {
            get
            {
                return DeliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    DeliveryFee = value;
                }

            }
        }
        public virtual double EstimatedCost
        {
            get
            {
                return (double)DeliveryFee + (Weight * 5);
            }
        }

        public Shipment(string trackingCode)
        {
            _TrackingCode = trackingCode;

            Destination = new DeliveryAddress();
        }
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _TrackingCode = trackingCode;
            _Description = description;
            _Weight = weight;
            _DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) _DeliveryFee = newFee;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($" TrackingCode: {TrackingCode}\n Description : {Description} \n Weight: {Weight} \n DeliveryFee: {DeliveryFee} \n Destination: {Destination.GetFullAddress()} \n EstimatedCost: {EstimatedCost}");
        }
        public void UpdateWeight(double NewWeight)
        {
            Weight = NewWeight;
        }
        public void UpdateWeight(double NewWeight, double ExtrePackingWight)
        {
            Weight = NewWeight + ExtrePackingWight;
        }



    }
}
