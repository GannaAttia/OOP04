using System;
using System.ComponentModel.Design;
using System.IO;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text;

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

            #region Q2: Shallow Copy vs Deep Copy

            #region a) What is a Shallow Copy?
            //Shallow Copy creates anew obj on the heap , but only the top level data
            //if the obj has value types those are fully dublicated 
            // if cintains a ref types only the memory address are copied not obj itself

            #endregion

            #region b) What is a Deep Copy?
            // Deep Copy creates a completelty independent duplicate 
            // of the original obj and all Ref Types 

            #endregion

            #region c) What happens to reference-type members when a Shallow Copy is created?
            // Remain Shared , the new copy only gets only a copy of the address poinying to the inner obj
            // this means both the original obj & Shallow copy point to same nested obj
            // so the original obj is also affected  
            #endregion

            #region d) What happens to reference-type members when a Deep Copy is created?
            // is fully dublicated , Deep Copy build a new instance of the nested obj 
            // so modifying one has zero impact on the other 
            #endregion

            #region e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // building a system that creates new user accounts based on a "Default User Profile" template.This master template object contains basic info, plus a reference-type property like a List<string> called AccessRoles(which defaults to "Guest" and "Basic").
            //If you use a Shallow Copy to create a new user from this template, the new user gets their own top-level object, but their AccessRoles list points to the exact same list in memory as the master template
            //Here is where the danger lies:
            //If you decide to upgrade this specific new user and add "Admin" to their AccessRoles list, you are actually modifying the shared list. Without realizing it, you have just poisoned your master template.From that moment on, every single new user created from the template will accidentally be granted "Admin" access!
            //A Deep Copy is required here. It ensures that when the master template is cloned, a brand-new, independent AccessRoles list is generated for the new user.Upgrading their permissions will only affect them, leaving the master template perfectly safe and untouched.
            #endregion
            #endregion

            #region Q3:Static Members

            #region a) What is a static field, and how is it different from an instance field?
            // Static Field belongs to calss itself , not to any specific obj
            // there is only shared copy of a static field in memory 
            // if any part of code changes a static field everything else interacting 
            // with that class sees the updated value

            // Instance Field belongs to specific obj . each time 
            // instantiate a class ussing the new , new independent copy of instance 
            // created i memory 
            // changing the field on one obj has zero effect on others
            #endregion

            #region b) What is a static method? Can a static method directly access instance members?
            // A Method belongs to  class itself rather than an instance
            // Can call direct from the class Name without needing to create
            // an obj  first

            // No, A static Method doesn't have "this" ref because it isn't tied 
            // to any specific obj.
            #endregion


            #region c) What is a static constructor, and when is it executed?
            // is a speacial paramerterless costructor used to intialize static 
            // fields or perform setup tasks that only need to happen once per app 
            // lifecycle , can call it manually , and can not take parameters 

            //it is trigered automatically by CLR , it runs once and before any constructors 
            #endregion

            #region d) What is a static class? Can you create an object from a static class?
            // Class declared with "Static" act as a container & strictly forced by the compiler 
            // to only contain static members
            // 
            //No , Cannot create an obj using "new" , because all of its members belong 
            // to the class level itself
            #endregion


            #endregion

            #region Q4: Extension Methods

            #region a) What is an Extension Method?
            //It is a special kind of static method that allows
            //you to "add" new methods to existing types without
            //modifying the original source code,
            //creating a derived class, or recompiling
            //the original type.
            #endregion

            #region b) What keyword must be used in the first parameter of an extension method?
            //The this keyword. The first parameter dictates
            //which type the method extends, and placing this
            //right before the type tells the compiler it is an extension method.
            #endregion

            #region c) Where must an extension method be declared?
            //It must be declared inside a top-level, non-generic static class.
            //The extension method itself must also be explicitly marked as static.
            #endregion

            #region d) Can an extension method access private members of the class it extends?
            //No. Despite looking like an instance method when called,
            //an extension method is still just a standard static method
            //living completely outside the target class. It behaves like external code,
            //meaning it can only access the public (or internal, if in the same assembly)
            //members of the class it is extending.
            #endregion


            #endregion

            #region Q5: Partial Classes and Partial Methods

            #region a) What is a Partial Class?
            //A partial class allows the definition of a single class, struct, or interface to be split
            //across multiple .cs files using the partial keyword.
            //To the C# compiler, it makes no difference; during compilation,
            //all the separate files are seamlessly
            //merged into one single, unified class.
            #endregion

            #region b) Why would a developer split one class into multiple files?
            //Protecting against Auto - Generated Code(The main reason): Frameworks like Windows Forms,
            //and Entity Framework use visual designers that automatically generate C# code. If a tool writes to
            //a file, any custom code you put in that same file would be overwritten the
            //next time the tool regenerates it. Partial classes solve this by putting the
            //auto-generated code in one file and your custom logic in another.
            //Team Collaboration: In scenarios where a class is exceptionally large, splitting it allows multiple developers to work on different parts of the same class simultaneously without causing merge conflicts in source control.
            #endregion

            #region c) What is a Partial Method?
            //A partial method is a method declared within a partial
            //class that has its signature in one file, while its actual
            //implementation (the code block) is optionally provided in another file.
            #endregion

            #region d) What happens if a declared partial method has no implementation?
            //the C# compiler handles it beautifully:
            //it completely removes the method signature and
            //completely erases every call to that method
            //throughout your entire program.
            #endregion


            #endregion


            #region obj copying
            //Shipment sh01 = new Shipment("sh01");
            //Shipment sh02 = sh01;


            #endregion

            #region Shallow Copy
            //Shipment sh01 = new Shipment("sh01");
            //Shipment sh02 = sh01.ShallowCopy();
            #endregion

            #region Deep Copy
            //Shipment sh01 = new Shipment("sh01");
            //Shipment sh02 = sh01.DeepCopy();
            #endregion

            #region Calling static method
            //int t= Shipment.GetTotalShipmentsCreated();
            //Console.WriteLine($"Total Shipments Created :{t}");
            #endregion

            #endregion

            #region Assignment05 /Main

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            StandardShipment shipment1 = new StandardShipment("SH01", "Laptop", 10, 50, new DeliveryAddress("Cairo", "Tahrir", 10));
            shipment1.Weight = 5;
            StandardShipment shipment2 = new StandardShipment("SH02", "Mobile", 50, 100, new DeliveryAddress("Cairo", "Tahrir", 10));

            Console.WriteLine("=== 1. Reference Assignment ===");
            Shipment refShipment = shipment1;
            Console.WriteLine($"Is refShipment exactly the same object as shipment1? {ReferenceEquals(shipment1, refShipment)} (Should be True)");

            Console.WriteLine("\n=== 2. Shallow Copy ===");
            Shipment shallowCopy = shipment1.ShallowCopy();
            Console.WriteLine($"Are Shallow Copy and Original the same object? {ReferenceEquals(shipment1, shallowCopy)} (Should be False)");
            Console.WriteLine($"Do they share the same DeliveryAddress object? {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)} (Should be True)");

            Console.WriteLine("\n=== 3. Deep Copy ===");
            Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine($"Are Deep Copy and Original the same object? {ReferenceEquals(shipment1, deepCopy)} (Should be False)");
            Console.WriteLine($"Do they share the same DeliveryAddress object? {ReferenceEquals(shipment1.Destination, deepCopy.Destination)} (Should be False)");

            Console.WriteLine("\n=== 4. Static Counter ===");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine("\n=== 5. Extension Methods ===");
            Console.WriteLine("Standard Shipment Summary: " + shipment1.GetSummary());
            Console.WriteLine($"Is Standard Shipment Delivered? {shipment1.IsDelivered()}");

            Console.WriteLine("\n=== 6. Partial Class & Method ===");
            Console.WriteLine("Updating Status for Shipment 2...");

            shipment2.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine("\nUpdating Status for Shipment 1 to Delivered...");
            shipment1.UpdateTrackingStatus("Delivered");

            Console.WriteLine($"Is Shipment 1 Delivered now? {shipment1.IsDelivered()} (Should be True)");

            Console.WriteLine("\n");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("All Checklist Items Demonstrated Successfully!");
            DeliveryUtilities.PrintSeparator();


            #endregion

            #region 6-Main
            //string city;
            //DeliveryCenter deliveryCenter = new DeliveryCenter();
            //Console.WriteLine("Enter The Center Name : ");
            //deliveryCenter.CenterName = Console.ReadLine();

            //string driverName;
            //Console.WriteLine("Enter The Driver Name : ");
            //driverName = Console.ReadLine();
            //Driver driver = new Driver(1, driverName, "0123659845165");

            //Console.WriteLine("----------------------------------");
            //Console.WriteLine($"Delivery Center {deliveryCenter.CenterName}");
            //Console.WriteLine("----------------------------------");
            //Console.WriteLine("Enter the City :");
            //city = Console.ReadLine();
            //string street;
            //Console.WriteLine("Enter the Street :");
            //street = Console.ReadLine();
            //int buildingNumber;
            //Console.WriteLine("Enter the Building Number:");
            //buildingNumber = Convert.ToInt32(Console.ReadLine());
            //DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

            //Console.WriteLine("--------------------------------------");
            //string trackingCode;
            //Console.WriteLine("Enter the tracking code:");
            //trackingCode = Console.ReadLine();
            //string description;
            //Console.WriteLine("Enter the description:");
            //description = Console.ReadLine();
            //double weight;
            //Console.WriteLine("Enter the weight:");
            //weight = Convert.ToDouble(Console.ReadLine());
            //double deliveryFee;
            //Console.WriteLine("Enter the Delivery Fee:");
            //deliveryFee = Convert.ToDouble(Console.ReadLine());
            //StandardShipment standardShipment = new StandardShipment(trackingCode,description,weight,deliveryFee,destination);
            //Console.WriteLine("--------------------------------------");

            //Console.WriteLine("Enter the tracking code:");
            //trackingCode = Console.ReadLine();
            //Console.WriteLine("Enter the description:");
            //description = Console.ReadLine();
            //Console.WriteLine("Enter the weight:");
            //weight = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter the Delivery Fee:");
            //deliveryFee = Convert.ToDouble(Console.ReadLine());
            //decimal extraFee;
            //Console.WriteLine("Enter the Extra Fee:");
            //extraFee = Convert.ToDecimal(Console.ReadLine());
            //ExpressShipment expressShipment = new ExpressShipment(trackingCode,description,weight,deliveryFee,destination,extraFee);
            //Console.WriteLine("--------------------------------------");

            //Console.WriteLine("Enter the tracking code:");
            //trackingCode = Console.ReadLine();
            //Console.WriteLine("Enter the description:");
            //description = Console.ReadLine();
            //Console.WriteLine("Enter the weight:");
            //weight = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter the Delivery Fee:");
            //deliveryFee = Convert.ToDouble(Console.ReadLine());
            //string destinationCuntry;
            //Console.WriteLine("Enter the Destination Cuntry:");
            //destinationCuntry = Console.ReadLine();
            //decimal customFee;
            //Console.WriteLine("Enter the Custom Fee: ");
            //customFee = Convert.ToDecimal(Console.ReadLine());
            //InternationalShipment internationalShipment = new InternationalShipment(trackingCode,description,weight,deliveryFee,destination,destinationCuntry,customFee);
            //Console.WriteLine("--------------------------------------");

            //deliveryCenter.AddShipment(standardShipment);
            //deliveryCenter.AddShipment(expressShipment);
            //deliveryCenter.AddShipment(internationalShipment);
            //Console.WriteLine("All Shipments Added Successfully \n");
            //deliveryCenter.PrintAllShipments();
            //deliveryCenter.PrintTrackingStatus();
            //deliveryCenter.PrintInsurances();

            //ITrackable[] itrackables = new ITrackable[] { standardShipment , expressShipment , internationalShipment}; 
            // foreach(ITrackable trackable in itrackables)
            //{
            //    Console.WriteLine(trackable.GetTrackingStatus());
            //}
            // Console.WriteLine("Trackable added Successfully");
            //IInsurable[] insurables = new IInsurable[] { standardShipment, (IInsurable)expressShipment, (IInsurable)internationalShipment };
            //foreach (IInsurable insurable in insurables)
            //{
            //    Console.WriteLine(insurable.CalculateInsurence());
            //}
            //Console.WriteLine("Insurance added Successfully");



            #endregion
        }
    }
}
