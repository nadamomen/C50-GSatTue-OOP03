using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class DeliveryHelper 
    {
        public void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
            Console.WriteLine();
        }
    }
}
