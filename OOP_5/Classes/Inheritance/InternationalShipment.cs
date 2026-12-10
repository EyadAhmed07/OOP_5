using OOP_5.Classes.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5.Classes.Inheritance
{
    internal class InternationalShipment:Shipment,ITrackable, IInsurable
    {
        private string? destinationCountry;
        private decimal customsFee;


        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,string trackstat,
            string destinationCountry,decimal customsFee):base(trackingCode,description,weight,deliveryFee,destination,trackstat)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }


        #region Properties
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    Console.WriteLine("Invalid Destination");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    Console.WriteLine("Invalid CustomsFee");
            }
        }

        public override decimal EstimatedCost => ((DeliveryFee + ((decimal)Weight * 5)) + CustomsFee);

        #endregion


        #region Methods

        public decimal CalculateInsurance()
        {
            return (0.12m * EstimatedCost);
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("In InternationalShipment class ");
        }

        public string GetTrackingStatus()
        {
            return ($"Shipment {TrackingCode} has been Delivered.");
        }

        public override void PrintShipment()
        {

            Console.WriteLine("     *International Shipment*");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight}");
            //Console.WriteLine($"Destination      : {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country : {destinationCountry} ");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee}");
            Console.WriteLine($"Custom Fee          : {customsFee} ");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost}");
        }
        #endregion

        public override Shipment CopyShipment()
        {
            return new InternationalShipment (this.TrackingCode, this.Description, this.Weight, this.DeliveryFee, this.Destination, this.TrackingStatus,this.DestinationCountry,this.CustomsFee);
        }
        public override Shipment ShallowCopy()
        {
            return (InternationalShipment)MemberwiseClone();
        }
        public override Shipment DeepCopy()
        {
            InternationalShipment internationalShipment = (InternationalShipment)MemberwiseClone();
            internationalShipment.Destination = new DeliveryAddress(Destination.BuildingNumber, Destination.Street, Destination.City);
            return internationalShipment;
        }

    }
}
