using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace OOP_5.Classes.Inheritance
{
    internal sealed class CompletedShipmen:Shipment
    {
        public CompletedShipmen(string trackingcode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,String track)
            : base(trackingcode, description, weight, deliveryFee, destination,track)
        {

        }

        public override decimal EstimatedCost => throw new NotImplementedException();

        public override Shipment CopyShipment()
        {
            throw new NotImplementedException();
        }

        public override Shipment DeepCopy()
        {
            throw new NotImplementedException();
        }

        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }

        public override Shipment ShallowCopy()
        {
            throw new NotImplementedException();
        }
    }
}
