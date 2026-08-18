using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP04
{
    internal class StandardShipment : Shipment , ITrackable , IInsurable
    {
        #region StandardShipment

        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }


        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
        public override decimal EstimatedCost => (decimal)(DeliveryFee + (Weight * 5));
        #endregion
        #region Implement ITrackable
        public string GetTrackingStatus()  
        => $"Shipment Tracking Code: {TrackingCode} is in Ready.";
        #endregion
        #region Implement IInsurable
        public decimal CalculateInsurence()
        {
            return EstimatedCost * 0.05m; 
        }
        #endregion
    }
}
