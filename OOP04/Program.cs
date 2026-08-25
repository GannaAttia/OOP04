namespace OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Q1: Object Copying

            #region a) What happens when you assign one object variable to another object variable?
            // you are not creating new copy of obj itself
            // you copy the ref that points to the obj on the heap 
            // because both variables now hold the same address 
            #endregion

            #region b) Does assigning one object to another create a new object? Explain.
            // No, a new obj is created in memory when i write new person for example 
            // but u just copy the ref which means u just copy the first address to the second 


            #endregion

            #region c) What is the difference between copying an object and copying its reference?
            //1-Copting an obj: new address allocated on heap , modifying the copy doesn't 
            // affect the orginal ,use .Clone() or MemberWiseClone() or manually copy prop
            //2-Copying a Ref: No new allocated address on the heap
            //Modifying one change the other 

            #endregion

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
