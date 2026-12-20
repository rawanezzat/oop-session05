namespace oop_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //#region  Part 01 — Theoretical Questions

            //#region Q1 Object Copying
            //Console.WriteLine("--------a-------");
            //Console.WriteLine("the reference copyied and the both be refrence to same object and any change in one of them affect the another");
            //Console.WriteLine("--------b-------");
            //Console.WriteLine("no because it only copies the reference");
            //Console.WriteLine("--------c-------");
            //Console.WriteLine("copying an object creates a new instance with the same values and independent lifecycle");
            //Console.WriteLine("copying its reference make two references to the same object");


            //#endregion

            //#region Q2 Shallow Copy vs Deep Copy

            //Console.WriteLine("--------a-------");
            //Console.WriteLine("A Shallow Copy creates a new object and copies its fields. However, reference-type members still refer to the same objects as the original.");
            //Console.WriteLine("--------b-------");
            //Console.WriteLine("A Deep Copy creates a new object and recursively copies all objects referenced by the original object.");
            //Console.WriteLine("--------c-------");
            //Console.WriteLine("copy the references so the original and the copy share the same reference");
            //Console.WriteLine("--------d-------");
            //Console.WriteLine("new object created so the original and the copy are independent");
            //Console.WriteLine("--------e-------");
            //Console.WriteLine("Deep Copy is safer when copying a shipment with a DeliveryAddress because changing the copied shipment's address should not affect the original shipment.");


            //#endregion

            //#region Q3 Static Members

            //Console.WriteLine("--------a-------");
            //Console.WriteLine("Static members belong to the class itself rather than to any specific instance belong to each object.");
            //Console.WriteLine("--------b-------");
            //Console.WriteLine("static methods it blong to class it self and can call without create object /no cant access");
            //Console.WriteLine("--------c-------");
            //Console.WriteLine("A static constructor initializes static members. It is executed automatically once, before the class is used for the first time. It cannot be called manually.");
            //Console.WriteLine("--------d-------");
            //Console.WriteLine("static class is a class that contains only static members. You cannot create an object from a static class.");


            //#endregion

            //#region Q4 Extension Methods

            //Console.WriteLine("--------a-------");
            //Console.WriteLine("An Extension Method allows us to add new methods to an existing class without modifying its original code.");
            //Console.WriteLine("--------b-------");
            //Console.WriteLine("this keyword");
            //Console.WriteLine("--------c-------");
            //Console.WriteLine("An extension method must be declared inside a static class, and the extension method itself must be static.");
            //Console.WriteLine("--------d-------");
            //Console.WriteLine("no cant access private members");


            //#endregion

            //#region Q5 Partial Classes and Partial Methods

            //Console.WriteLine("--------a-------");
            //Console.WriteLine("A Partial Class allows us to split one class definition into multiple files using the partial keyword. All parts are combined into one class at compile time.");
            //Console.WriteLine("--------b-------");
            //Console.WriteLine("to organize the code, make it easier to read and maintain, and separate different responsibilities.");
            //Console.WriteLine("--------c-------");
            //Console.WriteLine("A Partial Method is a method that is defined in one part of a partial class and implemented in another part.");
            //Console.WriteLine("--------d-------");
            //Console.WriteLine("If a partial method has no implementation and follows the rules for an optional partial method, its declaration and calls are removed by the compiler.");


            //#endregion


            //#endregion


            #region Part 02 — Practical
            //#region Q1 

            //StandardShipment shipment1 = new StandardShipment("123456", "Electronics", 2.5, 100, new DeliveryAddress("123 Main St", "Cityville", 12345));
            ////copy reference
            ////StandardShipment shipment2 = shipment1;

            //StandardShipment shipment2 = (StandardShipment)shipment1.CopyShipment();
            //Console.WriteLine(shipment1.PrintShipment());
            //Console.WriteLine(shipment2.PrintShipment());


            //#endregion

            //#region 2

            //#region Q2 - Shallow Copy

            //StandardShipment shipment3 = new StandardShipment(
            //    "123456",
            //    "Electronics",
            //    2.5,
            //    100,
            //    new DeliveryAddress("Cairo", "Main St", 12345)
            //);

            //StandardShipment shipment4 =
            //    (StandardShipment)shipment3.ShallowCopy();

            //Console.WriteLine("Before Change:");

            //Console.WriteLine($"Original: {shipment3.Destination.city}");

            //Console.WriteLine($"Copy: {shipment4.Destination.city}");

            //shipment4.Destination.city = "Giza";

            //Console.WriteLine("After Change:");

            //Console.WriteLine($"Original: {shipment3.Destination.city}");

            //Console.WriteLine($"Copy: {shipment4.Destination.city}");

            //Console.WriteLine(
            //    ReferenceEquals(shipment3, shipment4)
            //);

            //Console.WriteLine(
            //    ReferenceEquals(shipment3.Destination, shipment4.Destination)
            //);

            //#endregion
            //#endregion

            //#region Q3
            //#region Q3 - Deep Copy

            //StandardShipment shipment5 = new StandardShipment(
            //    "123456",
            //    "Electronics",
            //    2.5,
            //    100,
            //    new DeliveryAddress("Cairo", "Main St", 12345)
            //);

            //StandardShipment shipment6 =
            //    (StandardShipment)shipment5.DeepCopy();

            //Console.WriteLine("Before Change:");

            //Console.WriteLine(
            //    $"Original Address: {shipment5.Destination.city}"
            //);

            //Console.WriteLine(
            //    $"Copied Address: {shipment6.Destination.city}"
            //);

            //Console.WriteLine("After Change:");

            //shipment6.Destination.city = "Giza";

            //Console.WriteLine(
            //    $"Original Address: {shipment5.Destination.city}"
            //);

            //Console.WriteLine(
            //    $"Copied Address: {shipment6.Destination.city}"
            //);

            //Console.WriteLine(
            //    $"Same Shipment Object: {ReferenceEquals(shipment5, shipment6)}"
            //);

            //Console.WriteLine(
            //    $"Same Address Object: {ReferenceEquals(shipment5.Destination, shipment6.Destination)}"
            //);

            //#endregion
            //#endregion

            //#region Q4


            //#endregion
            //#region Q5


            //#endregion
            //#region Q6
            //Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            //#endregion
            //#region Q7
            //DeliveryUtilities.PrintSystemTitle();

            //Console.WriteLine("Creating Shipments...");

            //DeliveryUtilities.PrintSeparator();
            //#endregion

            //#region Q8
            //#endregion
            #region Q10
            #region Q10 - Partial Method

            //DeliveryUtilities.PrintSeparator();

            //Console.WriteLine("Partial Method");

            //shipment1.UpdateTrackingStatus("Delivered");

            #endregion
            #endregion

            #region 1. Static Utilities

            DeliveryUtilities.PrintSystemTitle();

            #endregion

            #region 2. Create Shipments

            Console.WriteLine("Creating Shipments...");

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Tahrir Street", 10);

            DeliveryAddress address2 =
                new DeliveryAddress("Alexandria", "Main Street", 20);

            DeliveryAddress address3 =
                new DeliveryAddress("Giza", "Nile Street", 30);

            StandardShipment shipment11 =
                new StandardShipment("SH001", "Standard Package", 3, 100, address1);

            ExpressShipment shipment22 =
                new ExpressShipment("SH002", "Express Package", 2, 150, address2, 40.8m) ;

            InternationalShipment shipment33  =
                new InternationalShipment("SH003", "International Package", 8, 200, address3,"test",90.0m);

            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");

            #endregion

            #region 3. Static Counter

            Console.WriteLine(
                $"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            #endregion

            #region 4. Object Copying - Reference Assignment

            Console.WriteLine("\nObject Copying:");

            Shipment assignedShipment = shipment11;

            Console.WriteLine($"Original Shipment: {shipment11.trackingcode}");
            Console.WriteLine($"Assigned Shipment: {assignedShipment.trackingcode}");

            Console.WriteLine(
                $"Same Object: {ReferenceEquals(shipment11 , assignedShipment)}");

            // CopyShipment creates a different Shipment object.
            Shipment copiedShipment = shipment11.CopyShipment();

            Console.WriteLine(
                $"CopyShipment - Same Object: {ReferenceEquals(shipment11, copiedShipment)}");

            #endregion

            #region 5. Shallow Copy

            Console.WriteLine("\nShallow Copy:");

            Console.WriteLine($"Original City Before: {shipment11.Destination.city}");

            Shipment shallowCopy = shipment11.ShallowCopy();

            shallowCopy.Destination.city = "Giza";

            Console.WriteLine($"Original City After: {shipment11.Destination.city}");
            Console.WriteLine($"Copied City After: {shallowCopy.Destination.city}");

            Console.WriteLine(
                $"Same DeliveryAddress Object: " +
                $"{ReferenceEquals(shipment11.Destination, shallowCopy.Destination)}");

            #endregion

            #region 6. Deep Copy

            Console.WriteLine("\nDeep Copy:");

            // Restore the original address before testing Deep Copy.
            shipment11.Destination.city = "Cairo";

            Console.WriteLine($"Original City Before: {shipment11.Destination.city}");

            Shipment deepCopy = shipment11.DeepCopy();

            deepCopy.Destination.city = "Giza";

            Console.WriteLine($"Original City After: {shipment11.Destination.city}");
            Console.WriteLine($"Copied City After: {deepCopy.Destination.city}");

            Console.WriteLine(
                $"Same DeliveryAddress Object: " +
                $"{ReferenceEquals(shipment11.Destination, deepCopy.Destination)}");

            #endregion

            #region 7. Extension Methods

            Console.WriteLine("\nExtension Methods:");

            shipment22.UpdateTrackingStatus("Out For Delivery");
            shipment33.UpdateTrackingStatus("Delivered");

            Console.WriteLine(shipment11.GetSummary());
            Console.WriteLine(shipment22.GetSummary());
            Console.WriteLine(shipment33.GetSummary());

            Console.WriteLine(
                $"SH001 Is Delivered : {shipment11.IsDelivered()}");

            Console.WriteLine(
                $"SH003 Is Delivered : {shipment33.IsDelivered()}");

            #endregion

            #region 8. Tracking Status

            Console.WriteLine("\nTracking Status:");

            shipment11.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine(
                $"Shipment Status: {shipment11.GetTrackingStatus()}");

            #endregion

            #region 9. Delivery Center - Assignment 04 Functionality

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Delivery Center");

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            deliveryCenter.AddShipment(shipment11);
            deliveryCenter.AddShipment(shipment22);
            deliveryCenter.AddShipment(shipment33);

            deliveryCenter.PrintAllShipments();

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(
                $"Total Shipments: {Shipment.GetTotalShipmentsCreated()}");

            #endregion

            #region 10. Partial Method

            Console.WriteLine("\nPartial Method:");

            shipment11.UpdateTrackingStatus("Delivered");

            #endregion

            #region 11. Assignment Completed

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();

            #endregion            Console.WriteLine("--------a-------");
            DeliveryUtilities.PrintSeparator();

            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine("Creating Shipments...");

            StandardShipment shipment111= new StandardShipment(
                "SH001",
                "Electronics",
                3,
                100,
                new DeliveryAddress("Cairo", "Main St", 123)
            );

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Laptop",
                2,
                150,
                new DeliveryAddress("Giza", "Nile St", 20),80.0m
            );

            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Books",
                8,
                200,
                new DeliveryAddress("Alexandria", "Sea St", 10), "test",150.0m
            );

            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");

            Console.WriteLine(
                $"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}"
            );

            #endregion


        }
    }
}
