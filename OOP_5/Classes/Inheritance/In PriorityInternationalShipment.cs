using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5.Classes.Inheritance
{
    internal class In_PriorityInternationalShipment:InternationalShipment
    {
        public In_PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string trackstat,
            string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee,destination, trackstat, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("In In_PriorityInternationalShipment Class ");
        }
    }
}
