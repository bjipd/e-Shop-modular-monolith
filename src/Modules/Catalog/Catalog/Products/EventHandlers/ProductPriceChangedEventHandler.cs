
namespace Catalog.Products.EventHandlers
{
    public class ProductPriceChangedEventHandler(ILogger<ProductPriceChangedEventHandler> logger)
    : INotificationHandler<ProductPriceChangedEvent>
    {
        public Task Handle(ProductPriceChangedEvent notification, CancellationToken cancellationToken)
        {
            //TODO: Publish product price changed integration event to update basket prices
            logger.LogInformation("Domain price changed event handled: {DomainEvent}", notification.GetType().Name);
            return Task.CompletedTask;
        }
    }
}