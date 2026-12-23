using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FirstAssignmentOop
{
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress destination { get; set; }
        public Shipment() { }
        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (weight * 5);
            }
        }
        public Shipment(string TrackingCode)
        {
            trackingCode = TrackingCode;
            description = "Unkown";
            weight = 1;
            deliveryFee = 50;
            destination = default;
        }
        public Shipment(string TrackingCode, string Description, decimal DeliveryFee, decimal Weight, DeliveryAddress Destination)
        {
            trackingCode = TrackingCode;
            description = Description;
            weight = Weight;
            deliveryFee = DeliveryFee;
            destination = Destination;
        }
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Unknown trackingCode");
                }
                else
                {
                    trackingCode = value;
                }
            }
        }
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Unknown description");
                }
                else
                {
                    description = value;
                }
            }


        }
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
                else
                {
                    Console.WriteLine("invalid deliveryFee ");
                }
            }
        }
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
                else
                {
                    Console.WriteLine("invalid Weight ");
                }
            }
        }
        public decimal UpadateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                return newFee;
            }else
            {
                return -1;
            }
        }
       public virtual void PrintShipment()
        {
            
            Console.WriteLine($"trackingCode:{trackingCode},description:{description},weight:{weight},deliveryFee:{deliveryFee},destination:{destination},estimatedCost:{EstimatedCost}");
        }
    }
    }
