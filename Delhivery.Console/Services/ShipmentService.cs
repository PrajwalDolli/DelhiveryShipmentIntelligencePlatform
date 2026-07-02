using Delhivery.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delhivery.ConsoleApp.Services
{
    public class ShipmentService
    {
        private readonly List<Shipment> _shipments = new List<Shipment>();
        public void BookShipment(Shipment shipment)
        {
            // Validate AWB Number
            if (string.IsNullOrWhiteSpace(shipment.AWBNumber))
            {
                throw new Exception("AWB Number cannot be empty.");
            }

            // Check Duplicate AWB
            if (_shipments.Any(s => s.AWBNumber == shipment.AWBNumber))
            {
                throw new Exception("AWB Number already exists.");
            }

            // Validate Weight
            if (shipment.WeightKg <= 0)
            {
                throw new Exception("Weight must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(shipment.SenderName))
                throw new Exception("Sender Name cannot be empty.");


            if (string.IsNullOrWhiteSpace(shipment.ReceiverName))
                throw new Exception("Receiver Name cannot be empty.");


            if (string.IsNullOrWhiteSpace(shipment.Origin))
                throw new Exception("Origin cannot be empty.");


            if (string.IsNullOrWhiteSpace(shipment.Destination))
                throw new Exception("Destination cannot be empty.");


            // Valid Statuses
            List<string> validStatuses = new List<string>()
            {
                "Booked",
                "In Transit",
                "Out for Delivery",
                "Delivered",
                "RTO"
            };

            if (!validStatuses.Contains(shipment.Status))
            {
                throw new Exception("Invalid Status.");
            }



            shipment.BookedAt = DateTime.Now;

            _shipments.Add(shipment);
        }

        //To list all the shipments
        public List<Shipment> ListShipments()
        {
            return _shipments;
        }

        //To update the status of a shipment
        public void UpdateStatus(string awb, string newStatus)
        {
            Shipment shipment = _shipments.FirstOrDefault(s => s.AWBNumber == awb);

            if (shipment == null)
            {
                throw new Exception("Shipment not found.");
            }

            List<string> validStatuses = new List<string>()
            {
            "Booked",
            "In Transit",
            "Out for Delivery",
            "Delivered",
            "RTO"
            };

            if (!validStatuses.Contains(newStatus))
            {
                throw new Exception("Invalid Status.");
            }

            shipment.Status = newStatus;

            if (newStatus == "Delivered")
            {
                shipment.DeliveredAt = DateTime.Now;
            }
        }

        //To cancel the shipment and remove it from the list
        public void CancelShipment(string awb)
        {
            var shipment = _shipments.FirstOrDefault(s => s.AWBNumber == awb);

            if (shipment == null)
            {
                throw new Exception("Shipment not found.");
            }

            _shipments.Remove(shipment);
        }
    }
}
