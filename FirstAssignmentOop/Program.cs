
using System.ComponentModel;
namespace FirstAssignmentOop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Smart Delivery Managment System");
            DeliveryAddress deliveryAddress = new DeliveryAddress(City: "assuit", Street: "azahra", BuildingNumber: 10);
            Console.WriteLine(deliveryAddress.GetFullAddree());
            DeliveryAddress deliveryAddress1 = deliveryAddress;
            deliveryAddress1.buildingNumber = 15;
            Console.WriteLine(deliveryAddress.GetFullAddree());
            Console.WriteLine(deliveryAddress1.GetFullAddree());
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Shipment shipment = new Shipment();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter your shipment info");
                Console.Write("Enter TrackingCode:");
                shipment.TrackingCode = Console.ReadLine();
                Console.Write("Enter Description:");
                shipment.Description = Console.ReadLine();
                Console.Write("Enter weight:");
                shipment.Weight = int.Parse(Console.ReadLine());
                Console.Write("Enter DeliveryFee:");
                shipment.DeliveryFee = decimal.Parse(Console.ReadLine());
                Console.Write("Enter Destination");
                Console.Write("Enter city:");
                deliveryAddress.city = Console.ReadLine();
                Console.Write("Enter Street:");
                deliveryAddress.street = Console.ReadLine();
                Console.Write("Enter buildingNumber:");
                deliveryAddress.buildingNumber = int.Parse(Console.ReadLine());
                Console.WriteLine("Shipment Added Successfully");
                Console.WriteLine("---------------------------------------");
                Console.WriteLine($"TrackingCode:{shipment.TrackingCode}");
                Console.WriteLine($"Description:{shipment.Description}");
                Console.WriteLine($"Weight:{shipment.Weight}");
                Console.WriteLine($"DeliveryFee:{shipment.DeliveryFee}");
                Console.Write($"Destination:{deliveryAddress.buildingNumber},");
                Console.Write($"{deliveryAddress.street},");
                Console.WriteLine($"{deliveryAddress.city}");
                Console.WriteLine($"EstimatedCost :{shipment.EstimatedCost}");
                Console.WriteLine("---------------------------------------");
            }
            Console.Write("Enter TrackingCode:");
            string trackCode = Console.ReadLine();
            Shipment result = deliveryCenter[trackCode];
            if (result != null)
            {
                Console.WriteLine("shipment is found");
                Console.Write($"trackingcode:{result.TrackingCode}");
                Console.WriteLine($"description:{result.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }
           // DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.WriteLine("Enter Delivery Center Name");
            deliveryCenter.centerName = Console.ReadLine();
            Console.WriteLine("Shipment Added Successfully");
            Console.WriteLine("Shipment Added Successfully");
            Console.WriteLine("Shipment Added Successfully");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center :{deliveryCenter.centerName}");
            Console.WriteLine("==========================================");
            StandardShipment standardShipment = new StandardShipment("SHOO1","Laptop",3,44,deliveryAddress);
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"TrackingCode:{standardShipment.TrackingCode}");
            Console.WriteLine($"Description:{standardShipment.Description}");
            Console.WriteLine($"Weight:{standardShipment.Weight}KG");
            Console.WriteLine($"Delivery Fee{standardShipment.DeliveryFee}EGP");
            Console.WriteLine($"Estimated Cost:{standardShipment.EstimatedCost}EGP");
            Console.WriteLine("---------------------------------------------");
            ExpressShipment expressShipment = new ExpressShipment("Cs","Computer Science",4,55,deliveryAddress,55);
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"TrackingCode:{expressShipment.TrackingCode}");
            Console.WriteLine($"Description:{expressShipment.Description}");
            Console.WriteLine($"Weight:{expressShipment.Weight}KG");
            Console.WriteLine($"Delivery Fee{expressShipment.DeliveryFee}EGP");
            Console.WriteLine($"Estimated Cost:{expressShipment.EstimatedCost}EGP");
            Console.WriteLine("---------------------------------------------");
            InternationalShipment internationalShipment = new InternationalShipment("SE", "Software Engineering", 4, 55, deliveryAddress,"Egypt", 55);
            Console.WriteLine("International Shipment");
            Console.WriteLine($"TrackingCode:{internationalShipment.TrackingCode}");
            Console.WriteLine($"Description:{internationalShipment.Description}");
            Console.WriteLine($"Weight:{internationalShipment.Weight}KG");
            Console.WriteLine($"Delivery Fee{internationalShipment.DeliveryFee}EGP");
            Console.WriteLine($"Estimated Cost:{internationalShipment.EstimatedCost}EGP");
            Console.WriteLine($"Destination Country :{internationalShipment.DestinationCountry}");
            Console.WriteLine($"Delivery Fee{internationalShipment.CustomsFee}EGP");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("Enter Tracking Code To Remove: ");
            trackCode = Console.ReadLine();
            deliveryCenter.RemoveShipment(trackCode);
            Console.WriteLine("Shipment Removed Successfully. ");
            Console.WriteLine("==========================================");
            Console.WriteLine("Remaing Shipments");
            Console.WriteLine("==========================================");
            deliveryCenter.PrintAllShipmment();






        }
    }
}
