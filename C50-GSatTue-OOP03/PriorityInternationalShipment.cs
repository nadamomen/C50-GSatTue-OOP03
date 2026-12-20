using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination , string destinationCountry1, decimal customFee1) : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry1, customFee1)
        {

        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Report");
        }
    }
}
