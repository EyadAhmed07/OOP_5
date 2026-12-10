using OOP_5.Classes.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5.Classes.Inheritance
{
    internal class ExpressShipment:Shipment,ITrackable, IInsurable
    {
        private decimal extraFee;


        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string trackStatus, decimal extraFee)
            :base(trackingCode, description, weight, deliveryFee, destination,trackStatus)
        {
            ExtraFee= extraFee;
            
        }


        #region properties
        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }

            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    Console.WriteLine("Invalid ExtraFee");
            }

        }

        public override decimal EstimatedCost => (DeliveryFee + ((decimal)Weight * 5) + ExtraFee); 
        #endregion


        
        #region Methods
        public decimal CalculateInsurance()
        {
            return 0.08m * EstimatedCost;
        }



        public string GetTrackingStatus()
        {
            return ($"Shipment {TrackingCode} is Out for Delivery.");
        }

        public override void PrintShipment()
        {

            Console.WriteLine("     *Express Shipment*");
            Console.WriteLine($"Tracking Code   : {TrackingCode}");
            Console.WriteLine($"Description     : {Description}");
            Console.WriteLine($"Weight          : {Weight}");
            //Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Delivery Fee    : {DeliveryFee}");
            Console.WriteLine($"Extra Fee       : {extraFee}");
            Console.WriteLine($"Estimated Cost  : {EstimatedCost}");
        }

        public override Shipment CopyShipment()
        {
            return new ExpressShipment(this.TrackingCode,this.Description,this.Weight,this.DeliveryFee,this.Destination,this.TrackingStatus,this.extraFee);
        }
        public override Shipment ShallowCopy()
        {
            return (ExpressShipment) MemberwiseClone();
        }
        public override Shipment DeepCopy()
        {
            ExpressShipment express = (ExpressShipment)MemberwiseClone();
            express.Destination = new DeliveryAddress(Destination.BuildingNumber, Destination.Street, Destination.City);
            return express;
        }
        #endregion
    }
}
