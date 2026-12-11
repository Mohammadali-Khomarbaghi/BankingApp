namespace Orleans.Grains.Abstractions;

public interface ICustomerGrain : IGrainWithGuidKey
{
    Task AddCheckingAccountAsync(Guid checkingAccountId);
    Task<decimal> GetNetWorth();
}
