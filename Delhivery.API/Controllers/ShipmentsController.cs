using Delhivery.API.DTOs;
using Delhivery.Data.Exceptions;
using Delhivery.Data.Repositories;
using Delhivery.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Delhivery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentsController : ControllerBase
    {
        private readonly ShipmentRepository _repository;

        private readonly string[] ValidStatuses =
            {
                "Booked",
                "In Transit",
                "Out for Delivery",
                "Delivered",
                "RTO"
            };

        public ShipmentsController(ShipmentRepository repository)
        {
            _repository = repository;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            var shipments = _repository.GetAll();

            return Ok(shipments);
        }

        [HttpGet("{awb}")]
        public IActionResult GetByAWB(string awb)
        {
            try
            {
                var shipment = _repository.GetByAWB(awb);

                return Ok(shipment);
            }
            catch (ShipmentNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        //[HttpGet("{awb}")]
        //public IActionResult GetByAWB(string awb)
        //{
        //    var shipment = _repository.GetByAWB(awb);

        //    return Ok(shipment);
        //}


        [HttpPost]
        public IActionResult BookShipment([FromBody] CreateShipmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AWBNumber))
            {
                return BadRequest("AWB Number is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.SenderName))
            {
                return BadRequest("Sender Name is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.ReceiverName))
            {
                return BadRequest("Receiver Name is required.");
            }

            if (dto.WeightKg <= 0)
            {
                return BadRequest("Weight must be greater than zero.");
            }

            // Create Shipment object from DTO
            var shipment = new Shipment
            {
                AWBNumber = dto.AWBNumber,
                SenderName = dto.SenderName,
                ReceiverName = dto.ReceiverName,
                Origin = dto.Origin,
                Destination = dto.Destination,
                WeightKg = dto.WeightKg,
                Status = "Booked",
                BookedAt = DateTime.Now
            };

            try
            {
                _repository.Book(shipment);
            }
            catch (DuplicateAwbException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }

            return CreatedAtAction(
                nameof(GetByAWB),
                new { awb = shipment.AWBNumber },
                shipment);
        }

        [HttpPut("{awb}/status")]
        public IActionResult UpdateStatus(string awb, [FromBody] UpdateStatusDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Status))
            {
                return BadRequest("Status is required.");
            }

            if (!ValidStatuses.Contains(dto.Status))
            {
                return BadRequest(new
                {
                    message = "Invalid status.",
                    validStatuses = ValidStatuses
                });
            }

            try
            {
                _repository.UpdateStatus(awb, dto.Status);

                var updatedShipment = _repository.GetByAWB(awb);

                return Ok(updatedShipment);
            }
            catch (ShipmentNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }


        //[HttpDelete("{id}")]
        //public IActionResult DeleteShipment(int id)
        //{
        //    _repository.Cancel(id);

        //    return NoContent();
        //}

        [HttpDelete("{id}")]
        public IActionResult DeleteShipment(int id)
        {
            bool deleted = _repository.Cancel(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = $"Shipment with ID{id} was not found."
                });
            }

            return NoContent();
        }

        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            var shipments = _repository.GetAll();

            var stats = new ShipmentStatsDto
            {
                Booked = shipments.Count(s => s.Status == "Booked"),

                InTransit = shipments.Count(s => s.Status == "In Transit"),

                OutForDelivery = shipments.Count(s => s.Status == "Out for Delivery"),

                Delivered = shipments.Count(s => s.Status == "Delivered"),

                RTO = shipments.Count(s => s.Status == "RTO")
            };

            return Ok(stats);
        }
    }
}