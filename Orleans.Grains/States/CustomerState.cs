using Orleans.Streams;

namespace Orleans.Grains.States;

[GenerateSerializer]
public class CustomerState<T>
{
    [Id(0)]
    public Dictionary<Guid, decimal> CheckingAccountBalanceById { get; set; } = new Dictionary<Guid, decimal>();
    [Id(1)]
    public Dictionary<Guid , StreamSubscriptionHandle<T>>? SubscriptionHandleById { get; set; } 
}
