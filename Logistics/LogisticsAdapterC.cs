namespace pr8.Logistics
{
    public class LogisticsAdapterC : IInternalDeliveryService
    {
        private ExternalLogisticsServiceC service = new();

        public void DeliverOrder(string orderId)
        {
            service.Dispatch(orderId);
        }

        public string GetDeliveryStatus(string orderId)
        {
            return service.Status(orderId);
        }
    }
}