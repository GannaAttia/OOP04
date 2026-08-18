using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP04
{
    internal class InternationalShipment : Shipment , ITrackable ,IInsurable
    {
        #region InternationalShipment
        private string destinationCountry = default!;
        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get { return (decimal)(DeliveryFee + (Weight * 5)) + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }


        #endregion

        #region Implement ITrackable
        public string GetTrackingStatus()
            => $"Shipment Tracking Code: {TrackingCode} has been Delivered.\r\n";
        #endregion
        #region Implement IInsurable
        public decimal CalculateInsurence()
        {
            return EstimatedCost * 0.12m;
        }
        #endregion
        public override void PrintShipment()
        {

            Console.WriteLine("Standard Shipment\n");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee:C}");
        }
        #region GenerateReport
        public virtual void GenerateCustomReport()
        {
            Console.WriteLine("International Shipment Report");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: {DeliveryFee:C}");
            Console.WriteLine($"Destination Address: {Destination}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee:C}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:C}");
        }
        #endregion
    }
}
