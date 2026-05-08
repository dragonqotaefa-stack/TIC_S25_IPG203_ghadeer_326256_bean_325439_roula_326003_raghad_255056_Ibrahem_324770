using System;
using ConsoleApp.Models;
using ConsoleApp.Services;
using ConsoleApp.Utilities;

namespace ConsoleApp
{
    internal class Program
    {
        using System;
using System.Collections.Generic;

// الكلاس الأساسي لوسيلة النقل (تجريد)
abstract class Vehicle
    {
        public string LicensePlate { get; set; }
        public double FuelConsumptionPerKm { get; set; } // استهلاك الوقود لكل كيلومتر
        public double DistanceDriven { get; set; } // المسافة المقطوعة
        public string VehicleType { get; protected set; }

        public Vehicle(string licensePlate, double fuelConsumptionPerKm, double distanceDriven)
        {
            LicensePlate = licensePlate;
            FuelConsumptionPerKm = fuelConsumptionPerKm;
            DistanceDriven = distanceDriven;
        }

        // حساب تكلفة الوقود
        public virtual double CalculateFuelCost(double fuelPrice)
        {
            return FuelConsumptionPerKm * DistanceDriven * fuelPrice;
        }

        // عرض معلومات الوسيلة
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"نوع المركبة: {VehicleType}");
            Console.WriteLine($"رقم اللوحة: {LicensePlate}");
            Console.WriteLine($"استهلاك الوقود لكل كم: {FuelConsumptionPerKm}");
            Console.WriteLine($"المسافة المقطوعة: {DistanceDriven}");
        }
    }

    // الكلاس المشتق من الكلاس الأساسي (وراثة)
    class Car : Vehicle
    {
        public Car(string licensePlate, double fuelConsumptionPerKm, double distanceDriven)
            : base(licensePlate, fuelConsumptionPerKm, distanceDriven)
        {
            VehicleType = "سيارة";
        }
    }

    class Bus : Vehicle
    {
        public Bus(string licensePlate, double fuelConsumptionPerKm, double distanceDriven)
            : base(licensePlate, fuelConsumptionPerKm, distanceDriven)
        {
            VehicleType = "حافلة";
        }
    }

    // الفئة المسؤولة عن إدارة الوسائل
    class TransportManager
    {
        public List<Vehicle> Vehicles { get; private set; }

        // الحدث عند إضافة وسيلة جديدة
        public event Action<Vehicle> OnVehicleAdded;

        public TransportManager()
        {
            Vehicles = new List<Vehicle>();
        }

        // إضافة وسيلة
        public void AddVehicle(Vehicle vehicle)
        {
            Vehicles.Add(vehicle);
            OnVehicleAdded?.Invoke(vehicle);
        }

        // عرض جميع الوسائل
        public void DisplayVehicles()
        {
            Console.WriteLine("قائمة وسائل النقل:");
            foreach (var v in Vehicles)
            {
                v.DisplayInfo();
                Console.WriteLine("---------------------");
            }
        }

        // حذف وسيلة حسب رقم اللوحة
        public bool RemoveVehicle(string licensePlate)
        {
            var vehicle = Vehicles.Find(v => v.LicensePlate == licensePlate);
            if (vehicle != null)
            {
                Vehicles.Remove(vehicle);
                Console.WriteLine($"تم حذف المركبة ذات اللوحة: {licensePlate}");
                return true;
            }
            else
            {
                Console.WriteLine("لم يتم العثور على المركبة بهذه اللوحة.");
                return false;
            }
        }

        // حساب تكلفة الوقود لكل الوسائل
        public double CalculateTotalFuelCost(double fuelPrice)
        {
            double totalCost = 0;
            foreach (var v in Vehicles)
            {
                totalCost += v.CalculateFuelCost(fuelPrice);
            }
            return totalCost;
        }

        // حساب العدد الكلي للوسائل
        public int GetTotalVehicles()
        {
            return Vehicles.Count;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TransportManager manager = new TransportManager();

            // الاشتراك في الحدث
            manager.OnVehicleAdded += v => Console.WriteLine($"تم إضافة مركبة جديدة: {v.VehicleType} لوحتها: {v.LicensePlate}");

            while (true)
            {
                Console.WriteLine("اختيارات النظام:");
                Console.WriteLine("1. إضافة وسيلة نقل");
                Console.WriteLine("2. عرض وسائل النقل");
                Console.WriteLine("3. حذف وسيلة نقل");
                Console.WriteLine("4. حساب تكلفة الوقود");
                Console.WriteLine("5. حساب عدد الوسائل");
                Console.WriteLine("6. خروج");
                Console.Write("اختر رقم العملية: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("اختر نوع الوسيلة:");
                        Console.WriteLine("1. سيارة");
                        Console.WriteLine("2. حافلة");
                        string typeChoice = Console.ReadLine();
                        Console.Write("أدخل رقم اللوحة: ");
                        string plate = Console.ReadLine();
                        Console.Write("أدخل استهلاك الوقود لكل كم: ");
                        double fuelPerKm = double.Parse(Console.ReadLine());
                        Console.Write("أدخل المسافة المقطوعة: ");
                        double distance = double.Parse(Console.ReadLine());

                        if (typeChoice == "1")
                        {
                            manager.AddVehicle(new Car(plate, fuelPerKm, distance));
                        }
                        else if (typeChoice == "2")
                        {
                            manager.AddVehicle(new Bus(plate, fuelPerKm, distance));
                        }
                        else
                        {
                            Console.WriteLine("اختيار غير صحيح");
                        }
                        break;
                    case "2":
                        manager.DisplayVehicles();
                        break;
                    case "3":
                        Console.Write("أدخل رقم اللوحة للحذف: ");
                        string delPlate = Console.ReadLine();
                        manager.RemoveVehicle(delPlate);
                        break;
                    case "4":
                        Console.Write("أدخل سعر لتر الوقود: ");
                        double fuelPrice = double.Parse(Console.ReadLine());
                        double totalCost = manager.CalculateTotalFuelCost(fuelPrice);
                        Console.WriteLine($"إجمالي تكلفة الوقود لجميع المركبات: {totalCost}");
                        break;
                    case "5":
                        Console.WriteLine($"عدد وسائل النقل الكلي: {manager.GetTotalVehicles()}");
                        break;
                    case "6":
                        Console.WriteLine("الخروج من البرنامج");
                        return;
                    default:
                        Console.WriteLine("اختيار غير صحيح، حاول مرة أخرى");
                        break;
                }
                Console.WriteLine();
            }
        }
    }