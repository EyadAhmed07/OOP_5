using OOP_5.Classes;
using OOP_5.Classes.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5.Classes
{
    internal class DeliveryCenter
    {
        private Shipment[] shipment = new Shipment[20];
        private string? centerName;



        #region Properties
        public Driver driver { get; set; }
        public string? CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    centerName = value;
                else
                    Console.WriteLine("Invalid  Delivery Center Name!");
            }
        } 
        #endregion


        #region indexers
        public Shipment this[int index]
        {
            get
            {
                if (index < shipment.Length && index >= 0)
                    return shipment[index];
                else
                    return default;

            }
            set
            {
                if (index < shipment.Length && index >= 0)
                    shipment[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        {

            get
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                {
                    for (int i = 0; i < shipment.Length; i++)
                    {
                        if (shipment[i] != null && shipment[i].TrackingCode == trackingCode)
                            return shipment[i];
                    }
                }
                else
                {
                    return default;
                }

                return default;
            }
        }
        #endregion


        #region  Methods
        int index = 0;
        public bool AddShipment(Shipment shipments)
        {

            if (index >= shipment.Length)
                return false;

            shipment[index] = shipments;
            index++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipment.Length; i++)
            {
                if (shipment[i] != null && shipment[i].TrackingCode == trackingCode)
                {
                    shipment[i] = null;
                    Console.WriteLine("Shipment Removed successfully");
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipment.Length; i++)
                if (shipment[i] != null)
                    shipment[i].PrintShipment();
            Console.WriteLine("_______________________________________________________\n");
        }


        public void PrintTrackingStatuses()
        {
            Console.WriteLine("-Tracking Status\n");

            foreach (Shipment item in shipment)
            {

                if (item is ITrackable t)
                {
                    Console.WriteLine($"{t.GetTrackingStatus()}\n");
                }
            }
        }

        public void PrintInsurance()
        {
            Console.WriteLine("-Insurance\n");

            foreach (Shipment item in shipment)
            {
                if (item is IInsurable i)
                {
                    Console.WriteLine($"{i.GetType().Name} Insurance: {i.CalculateInsurance()} EGP\n");
                }

            }

        }

        #endregion
    }
}
    
