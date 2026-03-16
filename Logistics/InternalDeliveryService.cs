using System;

namespace pr8.Logistics
{
    public class InternalDeliveryService : IInternalDeliveryService
    {
        public void DeliverOrder(string orderId)
        {
            Console.WriteLine($"Internal delivery started for order {orderId}");
        }

        public string GetDeliveryStatus(string orderId)
        {
            return $"Order {orderId} is in delivery.";
        }
    }
}