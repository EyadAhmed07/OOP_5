using OOP_5.Classes;
using OOP_5.Classes.Extensions;
using OOP_5.Classes.Inheritance;
using OOP_5;

namespace OOP_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            /*
             
             a)The another variable gets a copy of the reference 
              so both variables point to the same object. 
             
             b) No,it copy reference only

             c) Copying an object: Makes a second copy of the object. Changing one doesn't change the other.

             Copying its reference: doesn't make a new object,if you Changing another will change.
             
             */
            #endregion


            #region Question02
            /*
             
             a)Shallow Copy creates a new object, and copies the values of its fields into it.
             but in Reference types changing affects both classes.
             
             b)Deep Copy creates a new object that copies the values of its fields and recursively copies all nested objects, 
               so the copies are completely independent
             
             c)Reference types -> both point to same object so changing affects both.
             
             d)They are cloned into new inner objects in memory. Changing  object copy doesn'taffect the other.

             e) Is safe when you modify nested object

             */
            #endregion


            #region Question03
            /*
             
             a)Static fields belong to the class and it can sccessed using class name and shared by all objects
               instance fields belong to a object instance.
             
             b)Static method  belongs to the class itself, called only using class name and it can't access instance members.

             c) Static constructor intialize static Attributes , Cannot have access modifier or parameters and it 
                will be executed just one time before the first time the class is used.
            
             d)Is a containerfor static members and we cannot create object of a static class .  
             
             */

            #endregion



            #region Question04
            /*
             
            a) it let you add new methods to existing types without modifiy the original.

            b) this keywoard

            c) It Must be decleared as static method iside static class

            d) No,it can only access public
             
             
             */
            #endregion


            #region Question05
            /*
             
            a)A partial class allows you to split the definition of a class into multiple files. All parts are combined
              by the compiler into a single class.
            
            b)Makes developers work on the same class without Git conflicts.

            c) Is amethod decelaration without implementation. it can inplemented in another part
             
            d)It will be removed by the compiler

             */
            #endregion



            //----------------------------------------
            //
            // Part 02 — Practical
            //
            //-----------------------------------------


            NamedDeliveryUtilities.PrintSystemTitle();
            Console.WriteLine("\n");
            var addr1 = new DeliveryAddress(10, "Tahrir Street", "Cairo");
            var addr2 = new DeliveryAddress(20, "Nile Street", "cairo");
          

            StandardShipment shipment1 = new StandardShipment("SH001", "Books", 3m, 50, addr1, "In Transit");
            ExpressShipment shipment2 = new ExpressShipment("SH002", "Gadgets", 2, 80, addr2, "Out For Delivery",123);
            InternationalShipment shipment3 = new InternationalShipment("SH003", "Parts", 8m, 150, addr1,"Delivered","Egypt",500);


            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine("\n");

            #region Object Copying
            NamedDeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            NamedDeliveryUtilities.PrintSeparator();

            StandardShipment s1 = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Same Object: {shipment1.GetHashCode() == s1.GetHashCode()}");
            NamedDeliveryUtilities.PrintSeparator();
            #endregion

            Console.WriteLine("\n");

            #region Shallow Copy
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("-----------------------------");
            StandardShipment copiedShipment = (StandardShipment)shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {copiedShipment.Destination.City}");
            Console.WriteLine("After Changing..");
            copiedShipment.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {copiedShipment.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {shipment1.Destination.GetHashCode() == copiedShipment.Destination.GetHashCode()}");
            #endregion

            Console.WriteLine("\n");

            #region Deep Copy
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Deep copy");
            Console.WriteLine("-----------------------------");

            ExpressShipment CopiedShipment = (ExpressShipment)shipment2.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {shipment2.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {CopiedShipment.Destination.City}");
            Console.WriteLine("After Changing...");
            CopiedShipment.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {shipment2.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {CopiedShipment.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {shipment2.Destination.GetHashCode() == CopiedShipment.Destination.GetHashCode()}");
            #endregion

            Console.WriteLine("\n");

            #region Extension Methods
            NamedDeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            NamedDeliveryUtilities.PrintSeparator();
            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());
            Console.WriteLine($"{shipment1.TrackingCode} is Delivered: {shipment1.IsDelivered()}");
            Console.WriteLine($"{shipment3.TrackingCode} is Delivered: {shipment3.IsDelivered()}");

            #endregion

            Console.WriteLine("\n");
            NamedDeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status ");
            NamedDeliveryUtilities.PrintSeparator();
            Console.WriteLine($"Shipment1 current status"); 
            shipment1.UpdateTrackingStatus("Out For Delivery");
            shipment1.GetTrackingStatus();

            Console.WriteLine("\n");

            NamedDeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            NamedDeliveryUtilities.PrintSeparator();
            NamedDeliveryUtilities.PrintSystemTitle();
            Console.WriteLine("\n");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine("\n");

            // Partial Method 
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Partial Method");
            Console.WriteLine("-----------------------------");
            shipment1.UpdateTrackingStatus("Delivered");


        }
    }
}
