using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session05
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            return $"{shipment.trackingcode} | {shipmentType} | {shipment.weight} KG | {shipment.trackingcode}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.trackingcode == "Delivered";
        }
    }
}
