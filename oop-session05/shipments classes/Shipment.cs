using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session05
{
    internal abstract partial class Shipment
    {
        private string Trackingcode;

        private string  Description;

        private double Weight;
        private decimal Deliveryfee;

        private DeliveryAddress deliveryAddress;



        public Shipment(string trackingcode):this(trackingcode, "unknown", 1, 50, new DeliveryAddress())
        {
            //Trackingcode = trackingcode;
            //Description = "unknown";
            //Weight = 1;
            //Deliveryfee = 50;
            //deliveryAddress= "deliveryfee";

        }

        public Shipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress)
        {
            if (string.IsNullOrWhiteSpace(trackingcode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.", nameof(trackingcode));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description cannot be null or empty.", nameof(description));
            }

            if (weight <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than zero.");
            }

            if (deliveryfee <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(deliveryfee), "Delivery fee must be greater than zero.");
            }

            Trackingcode = trackingcode;
           this.Description = description;
           this.Weight = weight;
            this.Deliveryfee = deliveryfee;
            this.deliveryAddress = deliveryaddress;

            TotalShipmentsCreated++;

        }

        static Shipment()
        {
            TotalShipmentsCreated = 0;

            Console.WriteLine("Shipment System Initialized");
        }





        public string trackingcode 
        { get =>   Trackingcode;  }

        public string description
            {
            get => Description;
              set
            {
                if (!string.IsNullOrWhiteSpace(value)) { 
                    Description = value;

            }
            }
                }
        public double weight
        {
            get => Weight;
            set
            {
                if (value >0)
                {
                    Weight = value;
                }
            }
        }

        public decimal deliveryfee
        {
            get => Deliveryfee;
           private set
            {
                if (value>0)
                {
                    Deliveryfee = value;
                }
            }
        }

        public DeliveryAddress Destination
        {
            get => deliveryAddress;
            set => deliveryAddress = value;
        }
        //
      //virtual to allow use derived
        public abstract decimal EstimatedCost
        {
            get;
            //get => deliveryfee + ((decimal)weight * 5);
        }


        public string UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            { 
              deliveryfee = newFee;
                return $"Delivery fee updated to {newFee:C}.";
            }
            return "Invalid delivery fee. Please enter a positive value.";
        }

        public abstract string PrintShipment();
        //{
            //return $"Tracking Code: {trackingcode}\n" +
            //       $"Description: {description}\n" +
            //       $"Weight: {weight} kg\n" +
            //       $"Delivery Fee: {deliveryfee:C}\n" +
            //       $"Destination: {Destination.GetFullAddress()}\n" +
            //       $"Estimated Cost: {EstimatedCost:C}";
        //}

        public void updateweight(double newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }
        public void updateweight(double newWeight,double extrapackingweight)
        {
            
                weight = newWeight + extrapackingweight;
            
        }
        public Shipment CopyShipment()
        {
            return (Shipment)MemberwiseClone();
        }
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.city, Destination.street, Destination.buildingNumber);
            return copy;
        }

         static int TotalShipmentsCreated = 0;

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }





    }
}
