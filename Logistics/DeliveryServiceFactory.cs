namespace pr8.Logistics
{
    public static class DeliveryServiceFactory
    {
        public static IInternalDeliveryService Create(string type)
        {
            return type switch
            {
                "internal" => new InternalDeliveryService(),
                "A" => new LogisticsAdapterA(),
                "B" => new LogisticsAdapterB(),
                "C" => new LogisticsAdapterC(),
                _ => new InternalDeliveryService()
            };
        }
    }
}