using Orleans.Grains.Abstractions;
using Orleans.Grains.Events;
using Orleans.Grains.States;
using Orleans.Streams;

namespace Orleans.Grains.Grains;

public class CustomerGrain : Grain, ICustomerGrain , IAsyncObserver<BalanceChangeEvent>
{
    private readonly IPersistentState<CustomerState<BalanceChangeEvent>> _customerState;

    public CustomerGrain(
        [PersistentState("chekcingaccountbalance", "OrleansBlobStorage")] IPersistentState<CustomerState<BalanceChangeEvent>> customerState)
    {
        _customerState = customerState;
    }

    public async Task AddCheckingAccountAsync(Guid checkingAccountId)
    {
        _customerState.State.CheckingAccountBalanceById.Add(checkingAccountId, 0);
        var streamProvider = this.GetStreamProvider("OrleansQueueStream");
        var streamId = StreamId.Create("BalanceStream",checkingAccountId);
        var stream = streamProvider.GetStream<BalanceChangeEvent>(streamId);
        var streamHandle =  await stream.SubscribeAsync(this);
        _customerState.State.SubscriptionHandleById.Add(checkingAccountId, streamHandle);
        await _customerState.WriteStateAsync();
    }
    public override Task OnActivateAsync(CancellationToken cancellationToken)
    {
        if (_customerState.State.SubscriptionHandleById is not null)
        {
            foreach (var checkingAccountId in _customerState.State.SubscriptionHandleById.Keys)
            {
                var streamProvider = this.GetStreamProvider("OrleansQueueStream");
                var streamId = StreamId.Create("BalanceStream", checkingAccountId);
                var stream = streamProvider.GetStream<BalanceChangeEvent>(streamId);
                _customerState.State.SubscriptionHandleById[checkingAccountId].ResumeAsync(this);
            }
        }

        return base.OnActivateAsync(cancellationToken);
    }
    public async Task<decimal> GetNetWorth()
    {
        return _customerState.State.CheckingAccountBalanceById.Values.Sum();
    }

    public Task OnErrorAsync(Exception ex)
    {
        return Task.CompletedTask;
    }

    public async Task OnNextAsync(BalanceChangeEvent item, StreamSequenceToken? token = null)
    {
        var balanceDict = _customerState.State.CheckingAccountBalanceById;

        if (balanceDict.ContainsKey(item.CheckingAccountId))
        {
            balanceDict[item.CheckingAccountId] = item.Balance;
        }
        else
        {
            balanceDict.Add(item.CheckingAccountId, item.Balance);
        }

        await _customerState.WriteStateAsync();
    }
}
