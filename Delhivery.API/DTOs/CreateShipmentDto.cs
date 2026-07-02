namespace Delhivery.API.DTOs
{
    public class CreateShipmentDto
    {
        public string AWBNumber { get; set; }

        public string SenderName { get; set; }

        public string ReceiverName { get; set; }

        public string Origin { get; set; }

        public string Destination { get; set; }

        public double WeightKg { get; set; }
    }
}
