namespace C50_GSatTue_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Driver driver = new Driver();
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.driver = driver;
            DeliveryAddress deliveryAddress = new DeliveryAddress();
            StandardShipment standardShipment = new StandardShipment("H1","mobile",3.5,4.6m, deliveryAddress);
            ExpressShipment expressShipment  = new ExpressShipment("H2","radio",3.5,4.6m, deliveryAddress,15);
            InternationalShipment internationalShipment = new InternationalShipment("H3", "Laptop", 3.5, 4.6m, deliveryAddress,"sohag", 15);
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);
            deliveryCenter.PrintAllShipments();
            DeliveryHelper deliveryHelper = new DeliveryHelper();
            deliveryHelper.PrintShipmentDetails(standardShipment);
            deliveryHelper.PrintShipmentDetails(expressShipment);
            deliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine($"original wight: {standardShipment._Weight}");
            standardShipment.UpdateWeight(20);
            Console.WriteLine($"updated wight: {standardShipment._Weight}");
            standardShipment.UpdateWeight(21, 14);
            Console.WriteLine($"updated wight after Packing: {standardShipment._Weight}\n");
            
            Shipment[]shipments = new Shipment[3];
            shipments[0] = standardShipment;
            shipments[1] = expressShipment;
            shipments[2] = internationalShipment;
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }
            // sealed class can't be inherited and sealed method can't be overridden 
            // like internal class newshipment : CompletedShipment will give compile-error
            // and 
            // public override void GenerateCustomsReport()
            // {Console.WriteLine("Report");}
            // in a class which is inherite from PriorityInternationalShipment
            // will give compile-error
        }
    }
}
