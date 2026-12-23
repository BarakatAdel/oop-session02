using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FirstAssignmentOop
{
    public struct DeliveryAddress
    {
        public string city;
        public string street;
        public int buildingNumber;
        public DeliveryAddress(string City,string Street,int BuildingNumber)
        {
            city = City;
            street = Street;
            buildingNumber = BuildingNumber;
        }
        public string GetFullAddree()
        {
            return $"{city} , {street} , buildingNumber:{buildingNumber}";
        }
    }
}
