using System;

namespace pr8.Logistics
{
    public class ExternalLogisticsServiceA
    {
        public void ShipItem(int itemId)
        {
            Console.WriteLine($"ServiceA shipping item {itemId}");
        }

        public string TrackShipment(int shipmentId)
        {
            return $"ServiceA tracking shipment {shipmentId}";
        }
    }
}