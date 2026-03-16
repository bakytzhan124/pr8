namespace pr8.Logistics
{
    public class LogisticsAdapterB : IInternalDeliveryService
    {
        private ExternalLogisticsServiceB service = new();

        public void DeliverOrder(string orderId)
        {
            service.SendPackage(orderId);
        }

        public string GetDeliveryStatus(string orderId)
        {
            return service.CheckPackageStatus(orderId);
        }
    }
}