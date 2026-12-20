using System;
using System.Collections.Generic;
using System.Text;


namespace oop_session05
{
    internal abstract partial class Shipment
    {
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine(
                $"Tracking status changed to: {newStatus}"
            );
        }
    }
}