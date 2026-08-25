using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP04
{

    internal abstract partial class Shipment
    {
        private string trackingCode = default!;
        private String description = default!;
        private double weight;
        private double deliveryFee;
        private DeliveryAddress destination;
        public string Status { get; set; } = "In Transit";
        #region Q4) :Apply proper encapsulation using private fields and public properties with the following rules:
        // a)TrackingCode cannot be null, empty, or whitespace.
        //public string TrackingCode
        //{
        //    get { return trackingCode; }
        //    set
        //    {
        //        if (! string.IsNullOrWhiteSpace(value))
        //        {
        //            trackingCode = value;

        //        }
        //    }
        //}

        //// b)Description cannot be null, empty, or whitespace.
        //public string Description
        //{
        //    get { return description; }
        //    set
        //    {
        //        if (!string.IsNullOrWhiteSpace(value))
        //        {
        //            description = value;
        //        }
        //    }
        //}

        //// c)Weight must be greater than 0.
        //public double Weight
        //{
        //    get { return weight; }
        //    set
        //    {
        //        if (value > 0)
        //        {
        //            weight = value;
        //        }
        //    }
        //}
        //// d)DeliveryFee must be greater than 0.
        //public double DeliveryFee
        //{
        //    get { return deliveryFee; }
        //    set
        //    {
        //        if (value > 0)
        //        {
        //            deliveryFee = value;
        //        }
        //    }
        //}
        #endregion

        #region Q5: Add the following properties:
        // a)TrackingCode: read-only from outside the class.
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        //b)Description: read/write property with validation.
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        // c)Weight: read/write property with validation.
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        // d)DeliveryFee: public getter and private setter.
        public double DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        //e)Destination: public read/write property.
        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        // f) EstimatedCost: calculated property that returns DeliveryFee + (Weight * 5).

        #endregion


        #region 5-Static Constractor
        static Shipment()
        {
            TotalShipmentsCreated++;
            Console.WriteLine("Shipment System Initialized ");
        }
        #endregion

        #region Q6: Add constructor overloading to Shipment:
        // a) The first constructor receives only trackingCode.
        // b)•The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a default destination.
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown City", "Unknown Street", 0);
            TotalShipmentsCreated++;
        }

        //c) The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
        public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;

        }

        #endregion

        #region Q7:Add the following methods to Shipment:
        // A)UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
        public void UpdateDeliveryFee(double newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // B)PrintShipment(): prints all shipment information, including the estimated cost.



        #endregion


        // Assignment 03
        //1-Update the Shipment Class
        #region Convert EstimatedCost to a virtual 
        //EstimatedCost : Convert to a virtual property so each derived class can calculate its own cost.

        //public virtual decimal EstimatedCost => (decimal)(DeliveryFee + (Weight * 5));
        #endregion

        #region Convert PrintShipment Method to a virtual 

        //public virtual void PrintShipment()
        //{
        //    Console.WriteLine("Standard Shipment\n");
        //    Console.WriteLine($"Tracking Code  : {TrackingCode}");
        //    Console.WriteLine($"Description    : {Description}");
        //    Console.WriteLine($"Weight         : {Weight} KG");
        //    Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
        //    Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        //}
        #endregion

        #region Weight Update Method
        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(double baseWeight, double extraPackingWeight)
        {
            Weight = baseWeight + extraPackingWeight;
        }
        #endregion

        #region 2-Constructor Chaining




        #endregion

        #region Assignment 04
        #region Create Abstract Members
        #region Abstract Property

        public abstract decimal EstimatedCost { get; }

        #endregion
        # region Abstract Method
        public abstract void PrintShipment();
        #endregion
        #endregion
        #endregion

        #region Assignment05

        #region 4-Static Field
        public static int TotalShipmentsCreated = 0;

        #endregion

        #region 1-Object Copying

        #region create method: Shipment CopyShipment().
        //The method should create a copy of the current shipment.
        // مينفعش اعمل كلمة new مع كلاس abstract ولما بشيلها الكود  بيضرب ايرور ف اماكن كتير 

        //public Shipment CopyShipment()
        //{
        //    return new Shipment();
        //}
        #endregion



        #endregion

        #region 2-Shallow Copy
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        #endregion

        #region 3-Deep Copy
        public Shipment DeepCopy()
        {
            Shipment cloneShipment = (Shipment)this.MemberwiseClone();
            cloneShipment.Destination = new DeliveryAddress();
            return cloneShipment;

        }

        #endregion

        #region 6-Static Method 
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        #endregion

        #region 10-Partial Method 
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking Status Changed to :{newStatus}");
        }
        #endregion
        #endregion


    }
}
