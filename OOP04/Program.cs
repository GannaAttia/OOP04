namespace OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1: Abstraction

            #region A)What is Abstraction in Object-Oriented Programming?
            // Abstraction focuses on simplifying complex systems by modeling classes based on the essential
            // properties and behaviors an object should have, while hiding unnecessary implementation details.
            // It allows developers to create abstract classes and interfaces that define a blueprint for derived classes,
            // enabling them to work with objects at a higher level of abstraction 
            #endregion

            #region B)Why is abstraction considered one of the four pillars of OOP?
            //Because OOP is about modeling real - world objects while keeping their complexity manageable.
            //Abstraction allows you to:
            //Hide complexity → users don't need to understand internal implementation.
            //Focus on essential behavior → expose only what is necessary.
            //Reduce coupling → code using the object doesn't depend heavily on its internal implementation.
            //Make systems easier to maintain → you can change the internal implementation without changing how other code uses the object.
            #endregion

            #endregion

            #region Q2:Abstract Classes vs. Interfaces

            #region A)What is the difference between an Abstract Class and an Interface?
            //Abstract Class:
            //Can contain abstract methods and implemented methods , Can have instance variables/state
            //Can have a constructor
            //A class can usually inherit from only one abstract/base class
            //Used when classes share a common identity/base behavior
            //Interfaces:
            //Mainly defines methods that implementing classes must provide
            //Usually doesn't represent object state
            //Doesn't have a normal constructor
            //Used when unrelated classes share a common capability/contract
            #endregion

            #region B)When would you choose an Interface instead of an Abstract Class?
            // choose an Interface instead of an Abstract Class when you want to define a common
            // contract or capability that can be implemented by different, possibly unrelated classes.
            #endregion

            #region C)Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            /*
             A class cannot inherit from multiple abstract classes.
             A class can implement multiple interfaces.
            */

            #endregion



            #endregion

            #region 6-Main
            string city;
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            Console.WriteLine("Enter The Center Name : ");
            deliveryCenter.CenterName = Console.ReadLine();

            string driverName;
            Console.WriteLine("Enter The Driver Name : ");
            driverName = Console.ReadLine();
            Driver driver = new Driver(1, driverName, "0123659845165");

            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Delivery Center {deliveryCenter.CenterName}");
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Enter the City :");
            city = Console.ReadLine();
            string street;
            Console.WriteLine("Enter the Street :");
            street = Console.ReadLine();
            int buildingNumber;
            Console.WriteLine("Enter the Building Number:");
            buildingNumber = Convert.ToInt32(Console.ReadLine());
            DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

            Console.WriteLine("--------------------------------------");
            string trackingCode;
            Console.WriteLine("Enter the tracking code:");
            trackingCode = Console.ReadLine();
            string description;
            Console.WriteLine("Enter the description:");
            description = Console.ReadLine();
            double weight;
            Console.WriteLine("Enter the weight:");
            weight = Convert.ToDouble(Console.ReadLine());
            double deliveryFee;
            Console.WriteLine("Enter the Delivery Fee:");
            deliveryFee = Convert.ToDouble(Console.ReadLine());
            StandardShipment standardShipment = new StandardShipment(trackingCode,description,weight,deliveryFee,destination);
            Console.WriteLine("--------------------------------------");

            Console.WriteLine("Enter the tracking code:");
            trackingCode = Console.ReadLine();
            Console.WriteLine("Enter the description:");
            description = Console.ReadLine();
            Console.WriteLine("Enter the weight:");
            weight = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter the Delivery Fee:");
            deliveryFee = Convert.ToDouble(Console.ReadLine());
            decimal extraFee;
            Console.WriteLine("Enter the Extra Fee:");
            extraFee = Convert.ToDecimal(Console.ReadLine());
            ExpressShipment expressShipment = new ExpressShipment(trackingCode,description,weight,deliveryFee,destination,extraFee);
            Console.WriteLine("--------------------------------------");

            Console.WriteLine("Enter the tracking code:");
            trackingCode = Console.ReadLine();
            Console.WriteLine("Enter the description:");
            description = Console.ReadLine();
            Console.WriteLine("Enter the weight:");
            weight = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter the Delivery Fee:");
            deliveryFee = Convert.ToDouble(Console.ReadLine());
            string destinationCuntry;
            Console.WriteLine("Enter the Destination Cuntry:");
            destinationCuntry = Console.ReadLine();
            decimal customFee;
            Console.WriteLine("Enter the Custom Fee: ");
            customFee = Convert.ToDecimal(Console.ReadLine());
            InternationalShipment internationalShipment = new InternationalShipment(trackingCode,description,weight,deliveryFee,destination,destinationCuntry,customFee);
            Console.WriteLine("--------------------------------------");

            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);
            Console.WriteLine("All Shipments Added Successfully \n");
            deliveryCenter.PrintAllShipments();
            deliveryCenter.PrintTrackingStatus();
            deliveryCenter.PrintInsurances();

            ITrackable[] itrackables = new ITrackable[] { standardShipment , expressShipment , internationalShipment}; 
             foreach(ITrackable trackable in itrackables)
            {
                Console.WriteLine(trackable.GetTrackingStatus());
            }
             Console.WriteLine("Trackable added Successfully");
            IInsurable[] insurables = new IInsurable[] { standardShipment, (IInsurable)expressShipment, (IInsurable)internationalShipment };
            foreach (IInsurable insurable in insurables)
            {
                Console.WriteLine(insurable.CalculateInsurence());
            }
            Console.WriteLine("Insurance added Successfully");



            #endregion
        }
    }
}
