using OOP_5.Classes.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5.Classes.Inheritance
{
    internal class StandardShipment:Shipment,ITrackable, IInsurable
    {
        public StandardShipment(string trackingcode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string trackstat) 
            :base(trackingcode, description, weight, deliveryFee, destination,trackstat)
        {

        }

        public override decimal EstimatedCost => (DeliveryFee + ((decimal)Weight * 5));



        #region Methods
        public decimal CalculateInsurance()
        {
            return 0.05m * EstimatedCost;
        }

        public string GetTrackingStatus()
        {
            return ($"Shipment {TrackingCode} is Ready.");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("     *Standard Shipment*");
            Console.WriteLine($"Tracking Code    : {TrackingCode}");
            Console.WriteLine($"Description      : {Description}");
            Console.WriteLine($"Weight           : {Weight}");
            Console.WriteLine($"Delivery Fee     : {DeliveryFee}");
            //Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost   : {EstimatedCost}");
        }
        #endregion




        public override Shipment CopyShipment()
        {
            return new StandardShipment(this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination,this.TrackingStatus);
        }
        public override Shipment ShallowCopy()
        {
            return (StandardShipment)MemberwiseClone();
        }
        public override Shipment DeepCopy()
        {
            StandardShipment standard = (StandardShipment)MemberwiseClone();
            standard.Destination = new DeliveryAddress(Destination.BuildingNumber, Destination.Street, Destination.City);
            return standard;

        }




    }

}



