using Delhivery.ConsoleApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Delhivery.Domain.Models;

namespace Delhivery.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ShipmentService shipmentService = new ShipmentService();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine(" DELHIVERY SHIPMENT PLATFORM ");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Book Shipment");
                Console.WriteLine("2. List Shipments");
                Console.WriteLine("3. Update Status");
                Console.WriteLine("4. Cancel Shipment");
                Console.WriteLine("0. Exit");
                Console.WriteLine("======================================");

                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        try
                        {
                            Shipment shipment = new Shipment();

                            Console.Write("Enter AWB Number: ");
                            shipment.AWBNumber = Console.ReadLine();

                            Console.Write("Enter Sender Name: ");
                            shipment.SenderName = Console.ReadLine();

                            Console.Write("Enter Receiver Name: ");
                            shipment.ReceiverName = Console.ReadLine();

                            Console.Write("Enter Origin: ");
                            shipment.Origin = Console.ReadLine();

                            Console.Write("Enter Destination: ");
                            shipment.Destination = Console.ReadLine();

                            Console.Write("Enter Weight (Kg): ");
                            shipment.WeightKg = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter Status: ");
                            shipment.Status = Console.ReadLine();

                            shipmentService.BookShipment(shipment);

                            Console.WriteLine();
                            Console.WriteLine(" Shipment Booked Successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine();
                            Console.WriteLine( ex.Message);
                        }

                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;

                    case 2:

                        var shipments = shipmentService.ListShipments();

                        Console.WriteLine();

                        if (shipments.Count == 0)
                        {
                            Console.WriteLine("No Shipments Found.");
                        }
                        else
                        {
                            Console.WriteLine("-----------------------------------------------------------------------------------------------");
                            Console.WriteLine("AWB\t\tSender\t\tReceiver\tStatus\t\tWeight");
                            Console.WriteLine("-----------------------------------------------------------------------------------------------");

                            foreach (var shipment in shipments)
                            {
                                Console.WriteLine($"{shipment.AWBNumber}\t{shipment.SenderName}\t\t{shipment.ReceiverName}\t\t{shipment.Status}\t\t{shipment.WeightKg}");
                            }

                            Console.WriteLine("-----------------------------------------------------------------------------------------------");
                        }

                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;

                    case 3:

                        try
                        {
                            Console.Write("Enter AWB Number: ");
                            string awb = Console.ReadLine();

                            Console.Write("Enter New Status: ");
                            string status = Console.ReadLine();

                            shipmentService.UpdateStatus(awb, status);

                            Console.WriteLine();
                            Console.WriteLine("✅ Shipment Status Updated Successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine();
                            Console.WriteLine( ex.Message);
                        }

                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;

                    case 4:

                        try
                        {
                            Console.Write("Enter AWB Number: ");
                            string awb = Console.ReadLine();

                            shipmentService.CancelShipment(awb);

                            Console.WriteLine();
                            Console.WriteLine("✅ Shipment Cancelled Successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine();
                            Console.WriteLine("❌ " + ex.Message);
                        }

                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;

                    case 0:
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}