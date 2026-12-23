using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
namespace FirstAssignmentOop
{
    public class DeliveryCenter
    {
        public string centerName { get; set; }
        private Shipment[] shipments = new Shipment[20];
        public DeliveryCenter() { }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                else
                {
                    return default;
                }
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }
        private int count = 0;
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine($"stored Coder :{shipments[i].TrackingCode}");
                    Console.WriteLine($"Entered code:{trackingCode}");
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {

                if (count >= shipments.Length)
                {
                    return false;
                }
                else
                {
                    shipments[count] = shipment;
                    count++;
                }
            }
            return true;
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]?.TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[count - 1] = default;
                    count--;
                    return true;

                }
            }
            return false;
        }
        public void PrintAllShipmment()
        {
            if (count == 0)
            {
                Console.WriteLine("No shipments remaining.");
                return;
            }
            for(int i = 0; i < count; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine(shipments[i]);
                }
            }
        }
        
       }
}
