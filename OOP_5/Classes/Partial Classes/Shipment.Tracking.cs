using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_5.Classes
{
    internal abstract partial class Shipment
    {

        public string TrackingStatus { get; set; }

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }
        partial void OnTrackingStatusChanged(string newStatus);
        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

    }
}
