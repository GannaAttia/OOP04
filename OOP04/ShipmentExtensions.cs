using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOP04
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG ";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            return string.Equals(shipment.Status, "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}
