using System;

namespace pr8.Logistics
{
    public class LogisticsAdapterA : IInternalDeliveryService
    {
        private ExternalLogisticsServiceA service = new();

        public void DeliverOrder(string orderId)
        {
            Console.WriteLine("AdapterA converting orderId to int");
            service.ShipItem(int.Parse(orderId));
        }

        public string GetDeliveryStatus(string orderId)
        {
            return service.TrackShipment(int.Parse(orderId));
        }
    }
}