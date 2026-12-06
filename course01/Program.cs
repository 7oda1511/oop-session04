//ass04 solution
using System;

namespace SmartDeliverySystem
{
    #region Part 01 - Q1: Abstraction
    /*
    Q1: Abstraction
    a) What is Abstraction in Object-Oriented Programming?
       - Abstraction is the process of hiding complex implementation details and showing
         only the essential features and behavior of an object to the user (focusing on
         "what" an object does rather than "how" it does it).

    b) Why is abstraction considered one of the four pillars of OOP?
       - Because it reduces system complexity, isolates the impact of changes (decoupling),
         improves code maintainability and extensibility, and allows developers to work
         with high-level contracts (abstract classes and interfaces) without needing to
         know internal implementation details.
    */
    #endregion

    #region Part 01 - Q2: Abstract Classes vs. Interfaces
    /*
    Q2: Abstract Classes vs. Interfaces
    a) What is the difference between an Abstract Class and an Interface?
       - Abstract Class:
         * Can contain both abstract members (without implementation) and concrete
           members (with implementation), fields/state, constructors, and various
           access modifiers.
         * Represents an "is-a" relationship and shares common base functionality
           among closely related classes.
       - Interface:
         * Defines a pure contract (what a class can do) without instance fields or
           constructors.
         * Members are public by default, and implementing classes must provide
           implementations for all declared members (unless default interface methods
           are used in C# 8+).
         * Represents a "can-do" capability across unrelated or related classes.

    b) When would you choose an Interface instead of an Abstract Class?
       - When you want to define a capability or contract (e.g., ITrackable, IInsurable)
         that can be implemented by multiple classes that do not share a common base class.
       - When a class needs to inherit multiple behaviors/contracts from different sources.
       - When you want loose coupling and runtime polymorphism through contracts without
         sharing state or fields.

    c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
       - Multiple abstract classes: No, C# does not support multiple class inheritance
         (a class can inherit from only one base/abstract class).
       - Multiple interfaces: Yes, a single class can implement as many interfaces as
         needed (separated by commas).
    */
    #endregion

    #region Part 02 - Base Structs & Relationships (Assignments 01, 02, 03)

    // Value Object (Composition with Shipment)
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // Aggregation with DeliveryCenter
    public class Driver
    {
        public string DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    #endregion

    #region Part 02 - Step 1 & Step 2: Abstract Shipment Class & Abstract Members

    public abstract class Shipment
    {
        private readonly string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode => _trackingCode;

        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Composition: Every Shipment owns a DeliveryAddress
        public DeliveryAddress Destination { get; set; }

        // Abstract Members (Step 2)
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        // Constructor Overloading (Kept from Assignment 01/02/03)
        protected Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Default City", "Default Street", 1))
        {
        }

        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "SH000";
            _description = !string.IsNullOrWhiteSpace(description) ? description : "Unknown";
            _weight = weight > 0 ? weight : 1m;
            _deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;
            Destination = destination;
        }

        // Existing Methods (Kept from Assignment 01 & 03)
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Method Overloading for Weight (From Assignment 03)
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }
    }

    #endregion

    #region Part 02 - Step 4: Create ITrackable Interface

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    #endregion

    #region Part 02 - Step 5: Create IInsurable Interface

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    #endregion

    #region Part 02 - Step 3: Update All Shipment Types (Inheriting Shipment & Implementing Interfaces)

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m; // 5% of EstimatedCost
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _extraFee = extraFee >= 0 ? extraFee : 0m;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m; // 8% of EstimatedCost
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = !string.IsNullOrWhiteSpace(destinationCountry) ? destinationCountry : "Unknown";
            _customsFee = customsFee >= 0 ? customsFee : 0m;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        // Virtual method from Assignment 03
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report generated for {TrackingCode} to {DestinationCountry} (Customs Fee: {CustomsFee} EGP).");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m; // 12% of EstimatedCost
        }
    }

    // Sealed Class from Assignment 03
    public sealed class CompletedShipment : Shipment
    {
        public DateTime CompletedDate { get; set; }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime completedDate)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CompletedDate = completedDate;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine($"Completed Shipment [{TrackingCode}] - Delivered on {CompletedDate:d}, Cost: {EstimatedCost} EGP");
        }
    }

    // Sealed Method from Assignment 03
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Fast-Track Customs Report for {TrackingCode} to {DestinationCountry}.");
        }
    }

    #endregion

    #region Part 02 - Step 6: Create DeliveryReport (Plus DeliveryHelper from Assignment 03)

    // Kept from Assignment 03
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
                shipment.PrintShipment();
        }
    }

    // New in Assignment 04 (Step 6)
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
                Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                string typeName = shipment switch
                {
                    StandardShipment => "Standard Shipment Insurance",
                    ExpressShipment => "Express Shipment Insurance",
                    InternationalShipment => "International Shipment Insurance",
                    _ => "Shipment Insurance"
                };
                Console.WriteLine($"{typeName}: {shipment.CalculateInsurance():F2} EGP");
            }
        }
    }

    #endregion

    #region Part 02 - Step 7: Update DeliveryCenter

    public class DeliveryCenter
    {
        private Shipment[] _shipments;

        public string CenterName { get; set; }
        public Driver AssignedDriver { get; set; } // Aggregation

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment[20];
        }

        // Integer Indexer (Kept from Assignment 01/02/03)
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        // String Indexer (Kept from Assignment 01/02/03)
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                        return _shipments[i];
                }
                return null;
            }
        }

        // AddShipment (Kept from Assignment 01/02/03)
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        // RemoveShipment (Kept from Assignment 02/03)
        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        // PrintAllShipments (Kept from Assignment 03)
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(CenterName);
            Console.WriteLine("==========================================");
            if (AssignedDriver != null)
            {
                Console.WriteLine($"Driver : {AssignedDriver.FullName}");
                Console.WriteLine("------------------------------------------");
            }

            foreach (Shipment shipment in _shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }

        // New in Assignment 04 (Step 7)
        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
    }

    #endregion

    #region Part 02 - Step 8: Main() Checklist

    internal class Program
    {
        static void Main(string[] args)
        {
            // Setup DeliveryCenter & Driver
            Driver driver = new Driver("D01", "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Delivery Center");
            center.AssignedDriver = driver;

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir St", 10);
            DeliveryAddress address2 = new DeliveryAddress("Alexandria", "Corniche Rd", 25);
            DeliveryAddress address3 = new DeliveryAddress("Berlin", "Hauptstrasse", 5);

            // a. Create one StandardShipment (Cost: 80 + (3 * 5) = 95 EGP)
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, address1);

            // b. Create one ExpressShipment (Cost: 60 + (2 * 5) + 30 = 100 EGP)
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, address2, 30m);

            // c. Create one InternationalShipment (Cost: 120 + (8 * 5) + 100 = 260 EGP)
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, address3, "Germany", 100m);

            // d. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e. Print all shipment details
            center.PrintAllShipments();

            // f. Print the tracking status of every shipment
            Console.WriteLine("\nTracking Status");
            center.PrintTrackingStatuses();

            // g. Print the insurance cost of every shipment
            Console.WriteLine("\nInsurance");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);

            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
            Console.WriteLine("\n--- Polymorphism via ITrackable[] ---");
            ITrackable[] trackableItems = { standard, express, international };
            foreach (ITrackable item in trackableItems)
            {
                DeliveryReport.PrintShipment(item);
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values
            Console.WriteLine("\n--- Polymorphism via IInsurable[] ---");
            IInsurable[] insurableItems = { standard, express, international };
            foreach (IInsurable item in insurableItems)
            {
                DeliveryReport.PrintInsurance(item);
            }

            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
        }
    }

    #endregion
}