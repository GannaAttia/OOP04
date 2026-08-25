using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP04
{
    internal abstract partial class Shipment
    {
		private string trackingStatus = "In Transit ";

		public string  TrackingStatus				
		{
			get { return trackingStatus; }
			set { trackingStatus = value; }
		}

		public string GetTrackingStatus() 
		{ 
			return trackingStatus;
		}

		partial void OnTrackingStatusChanged(string newStatus);
		public void UpdateTrackingStatus(string newStatus)
		{
			if (!string.IsNullOrEmpty(newStatus))
			{
				trackingStatus = newStatus;
				OnTrackingStatusChanged(newStatus);
			}
			else
			{
				Console.WriteLine($"Tracking Status invalid");
			}

		}
	}
}
