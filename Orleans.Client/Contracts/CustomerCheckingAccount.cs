using System.Runtime.Serialization;

namespace Orleans.Client.Contracts;

[DataContract]
public class CustomerCheckingAccount
{
    [DataMember]
    public Guid AccountId { get; init; }
}
