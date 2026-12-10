using OOP_5.Classes.Inheritance;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace OOP_5.Classes
{
    internal abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;


        #region Constructors
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
        }

        

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,string trackstat)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = weight;
            DeliveryFee = 50;
            this.Destination = destination;
            TrackingStatus = trackstat;
            TotalShipmentsCreated++;
        }


        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        #endregion


        #region Properties

        public static int TotalShipmentsCreated { get; set; }

        public abstract decimal EstimatedCost { get;  }
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode { get;  }
        public string? Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Invalid Describtion");
                else
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        //public virtual decimal EstimatedCost
        //{
        //    get
        //    {
        //        return (DeliveryFee + ((decimal)Weight * 5));
        //    }
        //}

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        #endregion


        #region Methods
        public void updateWeight(decimal weight)
        {
            
            Weight = weight;
            Console.WriteLine($"-->Updated Weight without Packing : {Weight} KG");

        }

        public void updateWeight(decimal weight, decimal extraPacking)
        {

            Weight = weight + extraPacking;

            Console.WriteLine($"-->Updated Weight After Packing : {Weight} KG");

        }

        public abstract void PrintShipment();



        public abstract Shipment CopyShipment();
        public abstract Shipment ShallowCopy();
        public abstract Shipment DeepCopy();

       public static int GetTotalShipmentsCreated()
       {

            return TotalShipmentsCreated;
       }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        #endregion
    }
}
