using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        public override void PrintShipment()
        {
            Console.WriteLine($" TrackingCode: {_TrackingCode}\n Description : {_Description} \n Weight: {_Weight} \n DeliveryFee: {_DeliveryFee} \n EstimatedCost: {EstimatedCost}");

        }
    }
}
