using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP04
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
        public void PrintInsurence(IInsurable shipment)
        {
            Console.WriteLine($"Insurence cost: {shipment.CalculateInsurence()}");
        }
    }
}
