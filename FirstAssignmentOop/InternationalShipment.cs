using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstAssignmentOop
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
                else
                {
                    Console.WriteLine("you should enter destinationCountry");
                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }
        public InternationalShipment(string trackingCode,string description,decimal weight ,decimal deliveryFee,DeliveryAddress destination,string destinationCountry,decimal customsFee):base(trackingCode,description,weight,deliveryFee,destination)
        {
            destinationCountry = DestinationCountry;
            customsFee = CustomsFee;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + customsFee;
            }
        }
    }
}   
